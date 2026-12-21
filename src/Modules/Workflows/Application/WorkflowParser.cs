using System.Text.Json.Nodes;
using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Workflows.Application;

public static class WorkflowParser
{
    private static readonly string[] Triggers = ["ticket.created", "ticket.replied", "ticket.moved", "ticket.updated", "ticket.escalation_due", "schedule"];

    private static readonly HashSet<string> Operators = new(StringComparer.Ordinal)
    {
        "var", "missing", "missing_some",
        "and", "or", "!", "!!", "if",
        "is_equal", "===", "!=", "!==",
        "<", ">", "<=", ">=",
        "in", "cat", "substr", "max", "min",
    };

    public static JsonObject Read(string yaml)
    {
        if (YamlValues.Read(yaml) is not JsonObject document)
        {
            throw new OtaiDeskRejectedException("A workflow is a mapping.");
        }

        Text(document, "name");
        Trigger(document);
        if (document["steps"] is not JsonArray steps || steps.Count == 0)
        {
            throw new OtaiDeskRejectedException("A workflow needs steps.");
        }

        Only(document, "name", "trigger", "steps");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var step in steps)
        {
            ValidateStep(step, ids);
        }

        return document;
    }

    public static JsonNode RequireWhen(JsonObject document, string stepId)
    {
        var step = Find(document["steps"] as JsonArray, stepId) ?? throw new OtaiDeskRejectedException($"Unknown step: {stepId}");
        if (step["when"] is not JsonNode rule)
        {
            throw new OtaiDeskRejectedException($"Step {stepId} has no condition.");
        }

        return rule;
    }

    private static void Trigger(JsonObject document)
    {
        if (document["trigger"] is not JsonObject trigger)
        {
            throw new OtaiDeskRejectedException("A workflow needs a trigger.");
        }

        var on = Text(trigger, "on");
        if (!Triggers.Contains(on, StringComparer.Ordinal))
        {
            throw new OtaiDeskRejectedException($"Unknown trigger: {on}");
        }

        if (on == "schedule")
        {
            var every = Text(trigger, "every");
            if (!WorkflowWords.Wait().IsMatch(every))
            {
                throw new OtaiDeskRejectedException("A schedule uses a duration such as 1d.");
            }

            Text(trigger, "at");
            Only(trigger, "on", "every", "at");
            return;
        }

        Only(trigger, "on");
    }

    private static void ValidateStep(JsonNode? node, HashSet<string> ids)
    {
        if (node is not JsonObject step)
        {
            throw new OtaiDeskRejectedException("A step is a mapping.");
        }

        var id = Text(step, "id");
        if (!WorkflowWords.Id().IsMatch(id))
        {
            throw new OtaiDeskRejectedException($"Step id {id} must be a lowercase word.");
        }

        if (!ids.Add(id))
        {
            throw new OtaiDeskRejectedException($"Duplicate step id: {id}");
        }

        switch (Kind(step, id))
        {
            case "when":
                ValidateWhen(step, id, ids);
                break;
            case "wait":
                ValidateWait(step);
                break;
            case "action":
                ValidateAction(step);
                break;
            case "stop":
                ValidateStop(step);
                break;
            case "for_each":
                ValidateEach(step, ids);
                break;
            default:
                throw new OtaiDeskRejectedException($"Step {id} has no kind.");
        }
    }

    private static void ValidateWhen(JsonObject step, string id, HashSet<string> ids)
    {
        Only(step, "id", "when", "then", "else");
        ValidateRule(step["when"], id);
        Children(step, "then", id, ids);
        if (step.ContainsKey("else"))
        {
            Children(step, "else", id, ids);
        }
    }

    private static void ValidateWait(JsonObject step)
    {
        Only(step, "id", "wait");
        var wait = Text(step, "wait");
        if (!WorkflowWords.Wait().IsMatch(wait))
        {
            throw new OtaiDeskRejectedException("A wait uses a duration such as 15m.");
        }
    }

    private static void ValidateAction(JsonObject step)
    {
        Only(step, "id", "action", "with", "save_as");
        var action = Text(step, "action");
        if (!WorkflowWords.Id().IsMatch(action))
        {
            throw new OtaiDeskRejectedException($"Unknown action: {action}");
        }

        if (step.ContainsKey("save_as") && !WorkflowWords.Id().IsMatch(Text(step, "save_as")))
        {
            throw new OtaiDeskRejectedException("save_as is a lowercase word.");
        }

        if (step["with"] is JsonObject arguments)
        {
            foreach (var pair in arguments)
            {
                if (pair.Value is not JsonValue)
                {
                    throw new OtaiDeskRejectedException($"Action argument {pair.Key} is a value.");
                }
            }

            return;
        }

        if (step.ContainsKey("with"))
        {
            throw new OtaiDeskRejectedException("Action arguments are a mapping.");
        }
    }

    private static void ValidateStop(JsonObject step)
    {
        Only(step, "id", "stop");
        if (step["stop"] is not JsonValue value || !value.TryGetValue<bool>(out var stop) || !stop)
        {
            throw new OtaiDeskRejectedException("stop is true.");
        }
    }

    private static void ValidateEach(JsonObject step, HashSet<string> ids)
    {
        Only(step, "id", "for_each", "as", "max", "do");
        var source = Text(step, "for_each");
        if (!WorkflowWords.Path().IsMatch(source))
        {
            throw new OtaiDeskRejectedException("for_each names a saved list.");
        }

        if (!WorkflowWords.Id().IsMatch(Text(step, "as")))
        {
            throw new OtaiDeskRejectedException("as is a lowercase word.");
        }

        if (step["max"] is not JsonValue max || !max.TryGetValue<long>(out var count) || count is < 1 or > 100)
        {
            throw new OtaiDeskRejectedException("max is a count from 1 to 100.");
        }

        Children(step, "do", Text(step, "id"), ids);
    }

    private static void Children(JsonObject step, string name, string id, HashSet<string> ids)
    {
        if (step[name] is not JsonArray children || children.Count == 0)
        {
            throw new OtaiDeskRejectedException($"Step {id} needs {name}.");
        }

        foreach (var child in children)
        {
            ValidateStep(child, ids);
        }
    }

    private static void ValidateRule(JsonNode? rule, string stepId)
    {
        if (rule is not JsonObject root || root.Count != 1)
        {
            throw new OtaiDeskRejectedException($"Step {stepId} condition is a JSON Logic rule.");
        }

        Walk(root, stepId);
    }

    private static void Walk(JsonNode? node, string stepId)
    {
        switch (node)
        {
            case null:
            case JsonValue:
                return;
            case JsonArray array:
                foreach (var item in array)
                {
                    Walk(item, stepId);
                }

                return;
            case JsonObject rule when rule.Count == 1:
                var name = rule.First().Key;
                if (name == "==")
                {
                    throw new OtaiDeskRejectedException("Write is_equal.");
                }

                if (!Operators.Contains(name))
                {
                    throw new OtaiDeskRejectedException($"Unknown JSON Logic operator: {name}");
                }

                Walk(rule[name], stepId);
                return;
            default:
                throw new OtaiDeskRejectedException($"Step {stepId} condition is a JSON Logic rule.");
        }
    }

    private static string Kind(JsonObject step, string id)
    {
        string[] kinds = ["when", "wait", "action", "stop", "for_each"];
        var present = kinds.Where(step.ContainsKey).ToArray();
        if (present.Length != 1)
        {
            throw new OtaiDeskRejectedException($"Step {id} needs one of when, wait, action, stop, or for_each.");
        }

        return present[0];
    }

    private static JsonObject? Find(JsonArray? steps, string stepId)
    {
        if (steps is null)
        {
            return null;
        }

        foreach (var node in steps)
        {
            if (node is not JsonObject step)
            {
                continue;
            }

            if (step["id"] is JsonValue id && id.TryGetValue<string>(out var name) && name == stepId)
            {
                return step;
            }

            var nested = Find(step["then"] as JsonArray, stepId) ?? Find(step["else"] as JsonArray, stepId) ?? Find(step["do"] as JsonArray, stepId);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }

    private static string Text(JsonObject node, string name)
    {
        if (node[name] is not JsonValue value || !value.TryGetValue<string>(out var text) || text.Trim().Length == 0)
        {
            throw new OtaiDeskRejectedException($"Missing {name}.");
        }

        return text.Trim();
    }

    private static void Only(JsonObject node, params string[] keys)
    {
        var extra = node.Select(pair => pair.Key).Except(keys, StringComparer.Ordinal).ToArray();
        if (extra.Length > 0)
        {
            throw new OtaiDeskRejectedException($"Unexpected field: {extra[0]}");
        }
    }
}
