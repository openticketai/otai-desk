using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Privacy.Application;
using OtaiDesk.Modules.Privacy.Domain;
using OtaiDesk.Modules.Privacy.Infrastructure;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Modules.Tickets.Infrastructure;
using OtaiDesk.Services;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class PrivacyTests
{
    [Fact]
    public async Task A_person_is_archived_and_a_restore_blanks_them_again()
    {
        await using var app = await TestDesk.Start("desk");
        var directory = Directory.CreateTempSubdirectory("otai-desk-erasure");
        try
        {
            var admin = await app.ApiActor();
            var hired = await app.Desk.CreateUser(admin, "ada@example.com", "Ada Lovelace", "agent", Designs.LightForrest);
            var ada = await app.Desk.ActorById(hired.Id) ?? throw new InvalidOperationException("ada missing");
            await app.Desk.CreateDefinition(admin, "phone", "Phone", "Phone", "string", "text", "text", "Person", false, null);
            ada = await app.Desk.ActorById(hired.Id) ?? throw new InvalidOperationException("ada missing");
            var own = await app.Tickets.Create(ada, new NewTicket("VPN for Ada", "open", new TicketFields(null, null, null, null), new Dictionary<string, string> { ["phone"] = "555-0100" }));
            await app.Tickets.Reply(ada, own.Ticket.Id, new ArticleDraft("My phone is 555-0100", "Phone", "ada@example.com", "text/plain", "agent", false));
            var other = await app.Tickets.Create(admin, new NewTicket("Office move", "open", new TicketFields(null, null, null, null), new Dictionary<string, string>()));
            await app.Tickets.Reply(ada, other.Ticket.Id, new ArticleDraft("Ada will be there", "Move", "ada@example.com", "text/plain", "agent", false));
            await app.Desk.CreateFaq(admin, "Reset", "Mail ada@example.com");
            var privacy = UseCases(app, directory.FullName);
            await privacy.RecordChat(ada, "where is my laptop");

            await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => privacy.EraseOwn(admin, DeskService.ApiActorId));
            await privacy.EraseOwn(ada, DeskService.ApiActorId);

            app.Db.ChangeTracker.Clear();
            var user = await app.Db.Users.SingleAsync(row => row.Id == ada.Id);
            Assert.False(user.IsActive);
            Assert.Equal(ErasureMarks.Email(ada.Id), user.Email);
            Assert.Equal(ErasureMarks.DisplayName, user.DisplayName);
            Assert.Null(user.OidcSubject);
            var requested = await app.Db.Set<Ticket>().Include(row => row.Articles).Include(row => row.Values).SingleAsync(row => row.Id == own.Ticket.Id);
            Assert.Equal("Removed", requested.Title);
            Assert.Equal("", requested.Articles[0].Body);
            Assert.Equal("", requested.Values[0].Value);
            var foreign = await app.Db.Set<Ticket>().Include(row => row.Articles).SingleAsync(row => row.Id == other.Ticket.Id);
            Assert.Equal("Office move", foreign.Title);
            Assert.Equal("", foreign.Articles[0].Body);
            var faq = await app.Db.Faqs.SingleAsync();
            Assert.DoesNotContain("ada@example.com", faq.Answer);
            Assert.Empty(await app.Db.Set<AiChatRow>().Where(row => row.UserId == ada.Id).ToListAsync());
            Assert.Contains(ada.Id.ToString("D"), await File.ReadAllTextAsync(Path.Combine(directory.FullName, "erasure-ledger.txt")));

            user.Email = "ada@example.com";
            user.DisplayName = "Ada Lovelace";
            user.IsActive = true;
            app.Db.Entry(requested).Property("Title").CurrentValue = "VPN for Ada";
            await app.Db.SaveChangesAsync();
            app.Db.ChangeTracker.Clear();

            await privacy.ApplyLedger();
            app.Db.ChangeTracker.Clear();
            var restored = await app.Db.Users.SingleAsync(row => row.Id == ada.Id);
            Assert.Equal(ErasureMarks.Email(ada.Id), restored.Email);
            Assert.False(restored.IsActive);
            var blanked = await app.Db.Set<Ticket>().SingleAsync(row => row.Id == own.Ticket.Id);
            Assert.Equal("Removed", blanked.Title);
        }
        finally
        {
            directory.Delete(true);
        }
    }

    [Fact]
    public async Task Old_rows_go_away_and_ai_chats_use_a_short_duration()
    {
        await using var app = await TestDesk.Start("desk");
        var directory = Directory.CreateTempSubdirectory("otai-desk-retention");
        try
        {
            var admin = await app.ApiActor();
            var privacy = UseCases(app, directory.FullName);
            var rules = await privacy.SaveRules(admin, RetentionKinds.Initial);
            Assert.Equal(24, rules.Single(rule => rule.Kind == RetentionKinds.AiChat).Hours);
            Assert.Equal(24 * 365, rules.Single(rule => rule.Kind == RetentionKinds.Ticket).Hours);
            await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => privacy.SaveRules(admin, [new RetentionSpan(RetentionKinds.AiChat, 0)]));

            var recent = await app.Tickets.Create(admin, new NewTicket("Recent", "open", new TicketFields(null, null, null, null), new Dictionary<string, string>()));
            var stale = await app.Tickets.Create(admin, new NewTicket("Stale", "open", new TicketFields(null, null, null, null), new Dictionary<string, string>()));
            await app.Tickets.Reply(admin, recent.Ticket.Id, new ArticleDraft("Still here", "Note", "api@helpdesk.local", "text/plain", "agent", false));
            var article = await app.Db.Set<Article>().SingleAsync();
            app.Db.Entry(await app.Db.Set<Ticket>().SingleAsync(row => row.Id == stale.Ticket.Id)).Property("CreatedAt").CurrentValue = DateTimeOffset.UtcNow.AddHours(-(24 * 365) - 1);
            app.Db.Entry(article).Property("CreatedAt").CurrentValue = DateTimeOffset.UtcNow.AddHours(-(24 * 365) - 1);
            var faq = await app.Desk.CreateFaq(admin, "Old", "Answer");
            app.Db.Entry(await app.Db.Faqs.SingleAsync(row => row.Id == faq.Id)).Property("CreatedAt").CurrentValue = DateTimeOffset.UtcNow.AddHours(-(24 * 365) - 1);
            app.Db.Set<AiChatRow>().Add(new AiChatRow
            {
                Id = Guid.NewGuid(),
                OrganizationId = admin.OrganizationId,
                UserId = admin.Id,
                Body = "yesterday",
                CreatedAt = DateTimeOffset.UtcNow.AddHours(-25),
            });
            app.Db.Set<AiChatRow>().Add(new AiChatRow
            {
                Id = Guid.NewGuid(),
                OrganizationId = admin.OrganizationId,
                UserId = admin.Id,
                Body = "just now",
                CreatedAt = DateTimeOffset.UtcNow,
            });
            await app.Db.SaveChangesAsync();

            await privacy.ApplyAll(DateTimeOffset.UtcNow);
            app.Db.ChangeTracker.Clear();
            Assert.Single(await app.Db.Set<Ticket>().ToListAsync());
            Assert.Equal(recent.Ticket.Id, (await app.Db.Set<Ticket>().SingleAsync()).Id);
            Assert.Empty(await app.Db.Set<Article>().ToListAsync());
            Assert.Empty(await app.Db.Faqs.ToListAsync());
            var chats = await app.Db.Set<AiChatRow>().ToListAsync();
            Assert.Single(chats);
            Assert.Equal("just now", chats[0].Body);
        }
        finally
        {
            directory.Delete(true);
        }
    }

    private static PrivacyUseCases UseCases(TestDesk app, string directory) =>
        new(new PrivacyStore(app.Db), new TicketPrivacy(app.Db), new FileErasureLedger(directory), TimeProvider.System, new DeskDbGate());
}
