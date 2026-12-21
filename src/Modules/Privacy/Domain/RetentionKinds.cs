using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Privacy.Domain;

public sealed record RetentionSpan(string Kind, int Hours);

public static class ErasureMarks
{
    public const string DisplayName = "Archived";
    public const string PasswordHash = "erased";

    public static string Email(Guid id) => $"archived+{id:N}@invalid.example";

    public static bool IsArchivedEmail(string email) =>
        email.StartsWith("archived+", StringComparison.Ordinal) && email.EndsWith("@invalid.example", StringComparison.Ordinal);
}

public static class RetentionKinds
{
    public const string Ticket = "ticket";
    public const string Article = "article";
    public const string Faq = "faq";
    public const string AiChat = "ai-chat";

    public static readonly IReadOnlyList<RetentionSpan> Initial =
    [
        new(Ticket, 24 * 365),
        new(Article, 24 * 365),
        new(Faq, 24 * 365),
        new(AiChat, 24),
    ];

    public static void Require(string kind, int hours)
    {
        if (Initial.All(span => span.Kind != kind))
        {
            throw new OtaiDeskRejectedException($"Unknown retention kind: {kind}");
        }
        if (hours < 1)
        {
            throw new OtaiDeskRejectedException("Retention must be at least 1 hour");
        }
    }
}
