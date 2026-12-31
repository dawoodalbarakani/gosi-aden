namespace SocialInsurance.Platform.Abstractions.Institution;

public sealed record InstitutionProfileDraft(
    string OfficialName,
    string? ShortName,
    string CountryCode,
    string JurisdictionCode,
    string DefaultLanguage,
    string TimeZone);

public sealed record InstitutionProfileSummary(
    Guid Id,
    string OfficialName,
    string? ShortName,
    string CountryCode,
    string JurisdictionCode,
    string DefaultLanguage,
    string TimeZone,
    int ProfileVersion,
    string Status);

public interface IInstitutionProfileStore
{
    Task<InstitutionProfileSummary?> GetAsync(CancellationToken cancellationToken = default);

    Task<InstitutionProfileSummary> CreateDraftAsync(
        InstitutionProfileDraft draft,
        CancellationToken cancellationToken = default);
}

public sealed class InstitutionProfileConflictException(string message) : Exception(message);
