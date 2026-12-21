namespace OtaiDesk.Services;

public sealed record ListedAccount(Guid Id, string Name, string? Domain, DateTimeOffset CreatedAt);

public sealed record ListedFaq(Guid Id, string Question, string Answer, DateTimeOffset UpdatedAt);
