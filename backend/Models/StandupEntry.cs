namespace StandupBuddy.Models;

public record StandupEntry(Guid Id, string UserName, string Yesterday, string Today, string Blockers, DateTime CreatedAt);
public record CreateEntryRequest(string UserName, string Yesterday, string Today, string Blockers);
public record UpdateEntryRequest(string Yesterday, string Today, string Blockers);