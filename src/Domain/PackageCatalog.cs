namespace OtaiDesk.Domain;

public sealed record DeskPackage(
    string Id,
    string Name,
    string Summary,
    IReadOnlyList<string> Requires,
    IReadOnlyDictionary<string, string> German);

public sealed record PackageListing(string Id, string Name, string Summary, bool Installed);

public static class PackageCatalog
{
    private static readonly IReadOnlyDictionary<string, string> FaqGerman = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["FAQ"] = "FAQ",
        ["Knowledge"] = "Wissensdatenbank",
        ["Knowledge entries. Tickets can link to an entry."] =
            "Wissenseinträge. Tickets können mit einem Eintrag verknüpft werden.",
        ["Install the FAQ package to use Knowledge."] =
            "Installieren Sie das FAQ-Paket, um Wissensdatenbank zu nutzen.",
    };

    private static readonly IReadOnlyDictionary<string, string> CmdbGerman = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["CMDB"] = "CMDB",
        ["Configuration items. A class, a name, a number, and custom attributes."] =
            "Konfigurationselemente. Eine Klasse, ein Name, eine Nummer und benutzerdefinierte Attribute.",
        ["Install the CMDB package to use Configuration items."] =
            "Installieren Sie das CMDB-Paket, um Konfigurationselemente zu nutzen.",
        ["All items"] = "Alle Elemente",
        ["Computers"] = "Computer",
        ["Rooms"] = "Räume",
        ["Network interfaces"] = "Netzwerkschnittstellen",
        ["Configuration items"] = "Konfigurationselemente",
        ["New class"] = "Neue Klasse",
        ["New item"] = "Neues Element",
        ["Parent"] = "Elternklasse",
        ["Class"] = "Klasse",
        ["Linked items"] = "Verknüpfte Elemente",
        ["Interfaces"] = "Schnittstellen",
        ["Ticket number"] = "Ticketnummer",
        ["Link ticket"] = "Ticket verknüpfen",
        ["Device"] = "Gerät",
        ["Lifecycle"] = "Lebenszyklus",
        ["Place"] = "Ort",
        ["Interface"] = "Schnittstelle",
        ["Serial"] = "Seriennummer",
        ["Model"] = "Modell",
        ["Room"] = "Raum",
        ["Purchased"] = "Gekauft",
        ["Warranty"] = "Garantie",
        ["Owner"] = "Besitzer",
        ["Building"] = "Gebäude",
        ["Address"] = "Adresse",
        ["MAC"] = "MAC",
        ["Open item"] = "Element öffnen",
    };

    public static readonly DeskPackage Faq = new(
        "faq",
        "FAQ",
        "Knowledge entries. Tickets can link to an entry.",
        [],
        FaqGerman);

    public static readonly DeskPackage Cmdb = new(
        "cmdb",
        "CMDB",
        "Configuration items. A class, a name, a number, and custom attributes.",
        [],
        CmdbGerman);

    private static readonly IReadOnlyDictionary<string, string> SlaGerman = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["SLA"] = "SLA",
        ["Response, follow-up, and solution times. Apply a template to new tickets."] =
            "Reaktions-, Nachfrage- und Lösungszeiten. Eine Vorlage gilt für neue Tickets.",
        ["Apply a template. Tickets opened after that follow its calendar. Tickets already open keep the clock they have."] =
            "Wenden Sie eine Vorlage an. Tickets, die danach geöffnet werden, folgen ihrem Kalender. Bereits offene Tickets behalten ihre Uhr.",
        ["Nothing is applied yet. New tickets have no SLA until you apply a template."] =
            "Noch ist keine Vorlage angewendet. Neue Tickets haben kein SLA, bis Sie eine Vorlage anwenden.",
        ["Next business day"] = "Nächster Arbeitstag",
        ["Same day"] = "Am selben Tag",
        ["Always on"] = "Immer verfügbar",
        ["A reply within 4 working hours. A follow-up within 8. Solved within two working days. Monday to Friday, 08:00–17:00."] =
            "Eine Antwort innerhalb von 4 Arbeitsstunden. Eine Nachfrage innerhalb von 8. Gelöst innerhalb von zwei Arbeitstagen. Montag bis Freitag, 08:00–17:00.",
        ["A reply within 1 working hour. A follow-up within 4. Solved the same working day. Monday to Friday, 08:00–17:00."] =
            "Eine Antwort innerhalb von 1 Arbeitsstunde. Eine Nachfrage innerhalb von 4. Am selben Arbeitstag gelöst. Montag bis Freitag, 08:00–17:00.",
        ["A reply within 15 minutes. A follow-up within 1 hour. Solved within 4 hours. Nights and weekends count."] =
            "Eine Antwort innerhalb von 15 Minuten. Eine Nachfrage innerhalb von 1 Stunde. Gelöst innerhalb von 4 Stunden. Nächte und Wochenenden zählen.",
        ["Response"] = "Reaktion",
        ["Follow-up"] = "Nachfrage",
        ["Solution"] = "Lösung",
        ["met"] = "eingehalten",
        ["due"] = "fällig",
        ["overdue"] = "überschritten",
        ["Response time passed"] = "Reaktionszeit überschritten",
        ["Follow-up time passed"] = "Nachfragezeit überschritten",
        ["Solution time passed"] = "Lösungszeit überschritten",
        ["Install the SLA package first."] = "Installieren Sie zuerst das SLA-Paket.",
        ["Apply"] = "Anwenden",
    };

    public static readonly DeskPackage Sla = new(
        "sla",
        "SLA",
        "Response, follow-up, and solution times. Apply a template to new tickets.",
        [],
        SlaGerman);

    public static readonly IReadOnlyList<DeskPackage> Shipped = [Faq, Cmdb, Sla];

    public static string? German(string name)
    {
        foreach (var package in Shipped)
        {
            if (package.German.TryGetValue(name, out var value))
            {
                return value;
            }
        }
        return null;
    }

    public static DeskPackage Require(string id)
    {
        var package = Shipped.FirstOrDefault(item => item.Id == id);
        return package ?? throw new OtaiDeskRejectedException($"Unknown package: {id}");
    }

    public static void RequireInstall(DeskPackage package, IReadOnlySet<string> installed)
    {
        var missing = package.Requires.Where(id => !installed.Contains(id)).Select(id => Require(id).Name).ToArray();
        if (missing.Length > 0)
        {
            throw new OtaiDeskRejectedException($"Install {string.Join(", ", missing)} first.");
        }
    }

    public static void RequireUninstall(string id, IReadOnlySet<string> installed, IReadOnlyList<DeskPackage> catalog)
    {
        var blockers = catalog.Where(package => installed.Contains(package.Id) && package.Requires.Contains(id)).Select(package => package.Name).ToArray();
        if (blockers.Length > 0)
        {
            throw new OtaiDeskRejectedException($"Uninstall {string.Join(", ", blockers)} first.");
        }
    }
}
