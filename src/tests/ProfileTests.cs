using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class ProfileTests
{
    [Fact]
    public async Task A_person_changes_only_the_profile_fields_their_role_allows()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var hired = await app.Desk.CreateUser(admin, "ada@example.com", "Ada", "agent", Designs.LightForrest);
        var ada = await app.Desk.ActorById(hired.Id) ?? throw new InvalidOperationException("ada missing");
        Assert.Contains(Rights.ProfileFirstName, ada.Rights);
        Assert.Contains(Rights.ProfilePassword, ada.Rights);

        await app.Desk.UpdateOwnProfile(ada, "Ada", "Lovelace", "ada.lovelace@example.com");
        app.Db.ChangeTracker.Clear();
        var stored = await app.Db.Users.SingleAsync(row => row.Id == ada.Id);
        Assert.Equal("Ada", stored.FirstName);
        Assert.Equal("Lovelace", stored.LastName);
        Assert.Equal("Ada Lovelace", stored.DisplayName);
        Assert.Equal("ada.lovelace@example.com", stored.Email);
        Assert.Equal("oidc", stored.PasswordHash);
        Assert.Equal(ProfilePassword.Action, app.Desk.BeginPasswordChange(ada));

        var guest = new RoleRow { Id = Guid.NewGuid(), Name = "guest" };
        app.Db.Roles.Add(guest);
        await app.Db.SaveChangesAsync();
        var limitedUser = await app.Desk.CreateUser(admin, "bea@example.com", "Bea Guest", "guest", Designs.LightForrest);
        var bea = await app.Desk.ActorById(limitedUser.Id) ?? throw new InvalidOperationException("bea missing");
        var denied = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.UpdateOwnProfile(bea, "Beatrice", "Other", "bea.other@example.com"));
        Assert.Equal("You cannot change your first name", denied.Message);
        var password = Assert.Throws<OtaiDeskRejectedException>(() => app.Desk.BeginPasswordChange(bea));
        Assert.Equal("You cannot change your password", password.Message);
        app.Db.ChangeTracker.Clear();
        var unchanged = await app.Db.Users.SingleAsync(row => row.Id == bea.Id);
        Assert.Equal("Bea", unchanged.FirstName);
        Assert.Equal("Guest", unchanged.LastName);
        Assert.Equal("bea@example.com", unchanged.Email);

        var agent = await app.Db.Roles.Include(row => row.Rights).SingleAsync(row => row.Name == "agent");
        var firstName = agent.Rights.Single(row => row.Name == Rights.ProfileFirstName);
        agent.Rights.Remove(firstName);
        await app.Db.SaveChangesAsync();
        app.Db.ChangeTracker.Clear();
        var narrowed = await app.Desk.ActorById(ada.Id) ?? throw new InvalidOperationException("ada missing");
        var blocked = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.UpdateOwnProfile(narrowed, "Changed", "Byron", null));
        Assert.Equal("You cannot change your first name", blocked.Message);
        app.Db.ChangeTracker.Clear();
        var kept = await app.Db.Users.SingleAsync(row => row.Id == ada.Id);
        Assert.Equal("Ada", kept.FirstName);
        Assert.Equal("Lovelace", kept.LastName);

        await app.Desk.UpdateOwnProfile(narrowed, null, "Byron", null);
        app.Db.ChangeTracker.Clear();
        var renamed = await app.Db.Users.SingleAsync(row => row.Id == ada.Id);
        Assert.Equal("Ada", renamed.FirstName);
        Assert.Equal("Byron", renamed.LastName);
        Assert.Equal("Ada Byron", renamed.DisplayName);

        var taken = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.UpdateOwnProfile(narrowed, null, null, "bea@example.com"));
        Assert.Equal("Email is already in use", taken.Message);
    }
}
