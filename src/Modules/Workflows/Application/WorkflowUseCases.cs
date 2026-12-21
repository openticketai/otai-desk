using System.Text.Json.Nodes;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Workflows.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Workflows.Application;

public sealed class WorkflowUseCases(IWorkflowStore store, DeskDbGate gate)
{
    public async Task<WorkflowPublication> Publish(Actor actor, string yaml)
    {
        await using var hold = await gate.EnterAsync();
        var document = WorkflowParser.Read(yaml);
        var name = document["name"]!.GetValue<string>();
        var current = await store.Active(actor.OrganizationId, name);
        var version = current is null ? 1 : current.Version + 1;
        current?.Retire();
        var publication = WorkflowPublication.Create(actor.OrganizationId, name, version, document.ToJsonString());
        store.Add(publication);
        await store.Save();
        return publication;
    }

    public async Task<bool> Matches(Actor actor, Guid publicationId, string stepId, JsonNode data)
    {
        await using var hold = await gate.EnterAsync();
        var publication = await store.Find(actor.OrganizationId, publicationId) ?? throw new OtaiDeskRejectedException("Unknown workflow.");
        var document = JsonNode.Parse(publication.Definition) as JsonObject ?? throw new OtaiDeskRejectedException("A workflow is a mapping.");
        return WorkflowCondition.Satisfied(WorkflowParser.RequireWhen(document, stepId), data);
    }
}
