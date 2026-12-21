using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Cache;
using OtaiDesk.Data;
using OtaiDesk.Localization;
using OtaiDesk.Modules.Admin;
using OtaiDesk.Modules.Cmdb;
using OtaiDesk.Modules.Cmdb.Application;
using OtaiDesk.Modules.Cmdb.Infrastructure;
using OtaiDesk.Modules.Events;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Modules.Events.Infrastructure;
using OtaiDesk.Modules.Privacy;
using OtaiDesk.Modules.Search;
using OtaiDesk.Modules.Search.Application;
using OtaiDesk.Modules.Search.Infrastructure;
using OtaiDesk.Modules.Sla;
using OtaiDesk.Modules.Sla.Application;
using OtaiDesk.Modules.Sla.Infrastructure;
using OtaiDesk.Modules.Tickets;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Infrastructure;
using OtaiDesk.Modules.Views;
using OtaiDesk.Modules.Views.Application;
using OtaiDesk.Modules.Views.Infrastructure;
using OtaiDesk.Modules.Workflows;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Tests;

public sealed class TestDesk : IAsyncDisposable
{
    private readonly SqliteConnection connection;
    private readonly DeskDbGate gate;

    private TestDesk(
        SqliteConnection connection,
        OtaiDeskDb db,
        DeskService desk,
        WordingCache wording,
        MemoryDeskCache cache,
        TicketUseCases tickets,
        ITicketCatalog catalog,
        ViewUseCases views,
        SlaUseCases sla,
        CmdbUseCases cmdb,
        EventSubscriptionUseCases events,
        EventDispatcher dispatcher,
        ScriptedLookup lookup,
        RecordingPoster poster,
        DeskDbGate gate,
        SearchUseCases search,
        MemorySearchIndex index)
    {
        this.connection = connection;
        this.gate = gate;
        Db = db;
        Desk = desk;
        Wording = wording;
        Cache = cache;
        Signals = cache;
        Tickets = tickets;
        Catalog = catalog;
        Views = views;
        Sla = sla;
        Cmdb = cmdb;
        Events = events;
        Dispatcher = dispatcher;
        Lookup = lookup;
        Poster = poster;
        Search = search;
        Index = index;
    }

    public OtaiDeskDb Db { get; }
    public DeskService Desk { get; }
    public WordingCache Wording { get; }
    public IDeskCache Cache { get; }
    public IWorkSignal Signals { get; }
    public TicketUseCases Tickets { get; }
    public ITicketCatalog Catalog { get; }
    public ViewUseCases Views { get; }
    public SlaUseCases Sla { get; }
    public CmdbUseCases Cmdb { get; }
    public EventSubscriptionUseCases Events { get; }
    public EventDispatcher Dispatcher { get; }
    public ScriptedLookup Lookup { get; }
    public RecordingPoster Poster { get; }
    public SearchUseCases Search { get; }
    public MemorySearchIndex Index { get; }
    public const string WebhookKey = "test-desk-webhook-key";

    public static async Task<TestDesk> Start(string providerName, TimeProvider? clock = null)
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<OtaiDeskDb>().UseSqlite(connection).Options;
        IDeskModule[] modules = [new TicketsModule(), new SlaModule(), new CmdbModule(), new ViewsModule(), new AdminModule(), new EventsModule(), new WorkflowsModule(), new PrivacyModule(), new SearchModule()];
        var db = new OtaiDeskDb(options, modules);
        await db.Database.EnsureCreatedAsync();
        var time = clock ?? TimeProvider.System;
        var provider = new TicketProvider(providerName);
        var wording = new WordingCache();
        var cache = new MemoryDeskCache();
        var share = new WordingShare(wording, cache);
        var gate = new DeskDbGate();
        var desk = new DeskService(db, time, wording, gate, share);
        await desk.EnsureSeed(seedDemo: false);
        var store = new TicketStore(db);
        var definitions = new DeskServiceAttributeDefinitions(desk);
        var sla = new SlaUseCases(new SlaStore(db), time, gate);
        var outbox = new EventOutboxStore(db);
        var subscriptions = new EventSubscriptionStore(db, WebhookKey);
        var tickets = new TicketUseCases(store, definitions, provider, time, sla, outbox, gate, cache);
        var lookup = new ScriptedLookup();
        var poster = new RecordingPoster();
        var events = new EventSubscriptionUseCases(subscriptions, lookup, time, gate);
        var dispatcher = new EventDispatcher(outbox, subscriptions, lookup, poster, time);
        var catalog = new TicketCatalog(store, definitions, db, provider);
        var cmdb = new CmdbUseCases(new CmdbStore(db), catalog, gate);
        var views = new ViewUseCases(new ViewStore(db), catalog, cmdb, desk, time, gate);
        var index = new MemorySearchIndex();
        var search = new SearchUseCases(index, new DeskSearchCorpus(db, gate), modules);
        return new TestDesk(connection, db, desk, wording, cache, tickets, catalog, views, sla, cmdb, events, dispatcher, lookup, poster, gate, search, index);
    }

    public async Task<Actor> ApiActor()
    {
        var user = await Db.Users.Include(row => row.Roles).ThenInclude(row => row.Rights).FirstAsync(row => row.Id == DeskService.ApiActorId);
        var rights = user.Roles.SelectMany(role => role.Rights).Select(right => right.Name).ToHashSet();
        return new Actor(user.Id, user.OrganizationId, user.Email, user.DisplayName, rights, user.DesignId);
    }

    public async ValueTask DisposeAsync()
    {
        await Db.DisposeAsync();
        await connection.DisposeAsync();
        gate.Dispose();
    }
}
