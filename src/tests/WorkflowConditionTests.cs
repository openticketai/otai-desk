using System.Text.Json.Nodes;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Workflows.Application;
using OtaiDesk.Modules.Workflows.Infrastructure;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class WorkflowConditionTests
{
    private const string Unassigned = """
        name: Unassigned priority 1
        trigger:
          on: ticket.created
        steps:
          - id: priority
            when:
              and:
                - is_equal:
                    - var: ticket.priority
                    - "1"
                - "!":
                    var: ticket.owner
            then:
              - id: pause
                wait: 15m
              - id: still
                when:
                  "!":
                    var: ticket.owner
                then:
                  - id: move
                    action: set_queue
                    with:
                      queue: On-call
                    save_as: move
                  - id: tell
                    action: mail_queue
                    with:
                      queue: move.queue
                    save_as: mail
            else:
              - id: done
                stop: true
        """;

    [Fact]
    public void Priority_one_without_an_owner_matches()
    {
        var document = WorkflowParser.Read(Unassigned);

        var matched = WorkflowCondition.Satisfied(WorkflowParser.RequireWhen(document, "priority"), Ticket("1", owner: null));

        Assert.True(matched);
    }

    [Fact]
    public void Another_priority_does_not_match()
    {
        var document = WorkflowParser.Read(Unassigned);

        var matched = WorkflowCondition.Satisfied(WorkflowParser.RequireWhen(document, "priority"), Ticket("2", owner: null));

        Assert.False(matched);
    }

    [Fact]
    public void An_owner_does_not_match()
    {
        var document = WorkflowParser.Read(Unassigned);

        var matched = WorkflowCondition.Satisfied(WorkflowParser.RequireWhen(document, "priority"), Ticket("1", owner: "ada"));

        Assert.False(matched);
    }

    [Fact]
    public void An_unknown_operator_is_rejected()
    {
        var yaml = """
            name: Bad
            trigger:
              on: ticket.created
            steps:
              - id: check
                when:
                  like:
                    - var: ticket.priority
                    - "1"
                then:
                  - id: done
                    stop: true
            """;

        var error = Assert.Throws<OtaiDeskRejectedException>(() => WorkflowParser.Read(yaml));

        Assert.Contains("like", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_published_workflow_reloads_from_jsonb_and_matches()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();
        using var gate = new DeskDbGate();
        var workflows = new WorkflowUseCases(new WorkflowStore(desk.Db), gate);

        var publication = await workflows.Publish(actor, Unassigned);
        var again = await workflows.Publish(actor, Unassigned);
        var stored = await desk.Db.Set<Modules.Workflows.Domain.WorkflowPublication>().FindAsync(publication.Id);

        Assert.NotNull(stored);
        Assert.False(stored.Active);
        Assert.Equal(2, again.Version);
        Assert.Contains("\"is_equal\"", stored.Definition, StringComparison.Ordinal);
        Assert.True(await workflows.Matches(actor, again.Id, "priority", Ticket("1", owner: null)));
        Assert.False(await workflows.Matches(actor, again.Id, "still", Ticket("1", owner: "ada")));
    }

    private static JsonObject Ticket(string priority, string? owner)
    {
        var ticket = new JsonObject
        {
            ["priority"] = priority,
            ["owner"] = owner,
        };
        return new JsonObject { ["ticket"] = ticket };
    }
}
