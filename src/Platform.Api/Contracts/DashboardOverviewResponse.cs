namespace SocialInsurance.Platform.Api.Contracts;

public sealed record DashboardOverviewResponse(
    string DataStatus,
    DateTimeOffset AsOf,
    string? CurrencyCode,
    IReadOnlyList<DashboardMetric> Metrics,
    IReadOnlyDictionary<string, int> WorkflowSummary,
    IReadOnlyList<DashboardTaskItem> Tasks,
    IReadOnlyList<DashboardActivityItem> Activity,
    IReadOnlyList<string> Diagnostics);

public sealed record DashboardMetric(
    string Key,
    string Label,
    string Kind,
    decimal? Value,
    string? Unit,
    decimal? PreviousValue,
    decimal? ChangePercent);

public sealed record DashboardTaskItem(
    string Id,
    string Title,
    string Status,
    string Priority,
    DateTimeOffset? DueAt);

public sealed record DashboardActivityItem(
    string Id,
    string EventType,
    string Summary,
    DateTimeOffset OccurredAt);