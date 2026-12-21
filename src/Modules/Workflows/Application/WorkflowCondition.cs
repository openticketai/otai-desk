using System.Text.Json.Nodes;
using Json.Logic;
using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Workflows.Application;

public static class WorkflowCondition
{
    public static bool Satisfied(JsonNode rule, JsonNode data)
    {
        JsonNode? result;
        try
        {
            var copy = rule.DeepClone();
            UseEqual(copy);
            result = JsonLogic.Apply(copy, data);
        }
        catch (JsonLogicException ex)
        {
            throw new OtaiDeskRejectedException(ex.Message);
        }

        return Truthy(result);
    }

    private static void UseEqual(JsonNode? node)
    {
        switch (node)
        {
            case JsonArray array:
                foreach (var item in array)
                {
                    UseEqual(item);
                }

                break;
            case JsonObject rule:
                if (rule.ContainsKey("is_equal"))
                {
                    var args = rule["is_equal"];
                    rule.Remove("is_equal");
                    rule["=="] = args;
                }

                foreach (var pair in rule.ToArray())
                {
                    UseEqual(pair.Value);
                }

                break;
        }
    }

    private static bool Truthy(JsonNode? result)
    {
        if (result is null)
        {
            return false;
        }

        if (result is not JsonValue value)
        {
            return true;
        }

        if (value.TryGetValue<bool>(out var flag))
        {
            return flag;
        }

        if (value.TryGetValue<string>(out var text))
        {
            return text.Length > 0;
        }

        if (value.TryGetValue<double>(out var number))
        {
            return number != 0;
        }

        return true;
    }
}
