using OtaiDesk.Domain;
using OtaiDesk.Modules.Cmdb.Domain;

namespace OtaiDesk.Modules.Cmdb.Application;

public sealed record ClassRow(Guid Id, string Name, Guid? ParentId, string? ParentName);

public sealed record ItemField(string Name, string Label, string InputKind, string? Value, IReadOnlyList<FieldChoice> Choices);

public sealed record ItemEditor(Guid ClassId, string ClassName, Guid? ItemId, string Name, string Number, IReadOnlyList<ItemField> Fields);

public sealed record ShownFact(string Name, string Label, string GroupName, string? Value, string? Display);

public sealed record ShownCard(string Title, int Span, IReadOnlyList<IReadOnlyList<string>> Fields);

public sealed record RelatedItem(Guid Id, string ClassName, string Name, string Number);

public sealed record LinkedTicket(Guid Id, string Number, string Title, string Status);

public sealed record OpenItem(
    Guid Id,
    Guid ClassId,
    string ClassName,
    string Name,
    string Number,
    bool ShippedComputer,
    IReadOnlyList<ShownFact> Attributes,
    IReadOnlyList<ShownCard> Cards,
    IReadOnlyList<RelatedItem> Related,
    IReadOnlyList<LinkedTicket> Tickets)
{
    public string Text(string key)
    {
        if (key == ClassTree.Name)
        {
            return Name;
        }
        if (key == ClassTree.Number)
        {
            return Number;
        }
        var attribute = Attributes.First(item => item.Name == key);
        return attribute.Display ?? attribute.Value ?? "";
    }

    public string Caption(string key) => key switch
    {
        ClassTree.Name => "Name",
        ClassTree.Number => "Number",
        _ => Attributes.First(item => item.Name == key).Label,
    };
}
