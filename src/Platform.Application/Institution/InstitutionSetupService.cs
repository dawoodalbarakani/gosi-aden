using System.Globalization;
using SocialInsurance.Platform.Abstractions.Configuration;
using SocialInsurance.Platform.Abstractions.Institution;

namespace SocialInsurance.Platform.Application.Institution;

public sealed record InstitutionSetupResult(
    bool IsValid,
    InstitutionProfileSummary? Profile,
    IReadOnlyCollection<ConfigurationDiagnostic> Diagnostics);

public sealed class InstitutionSetupService(IInstitutionProfileStore store)
{
    public async Task<InstitutionSetupResult> CreateDraftAsync(
        InstitutionProfileDraft draft,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var diagnostics = Validate(draft);
        if (diagnostics.Count > 0)
        {
            return new(false, null, diagnostics);
        }

        if (await store.GetAsync(cancellationToken) is not null)
        {
            return Conflict("An institution profile already exists for this installation.");
        }

        try
        {
            var profile = await store.CreateDraftAsync(draft, cancellationToken);
            return new(true, profile, Array.Empty<ConfigurationDiagnostic>());
        }
        catch (InstitutionProfileConflictException)
        {
            return Conflict("An institution profile was created concurrently; only one profile is permitted.");
        }
    }

    private static List<ConfigurationDiagnostic> Validate(InstitutionProfileDraft draft)
    {
        var diagnostics = new List<ConfigurationDiagnostic>();
        Require(draft.OfficialName, "officialName", "INSTITUTION_OFFICIAL_NAME_REQUIRED", diagnostics);
        Require(draft.CountryCode, "countryCode", "INSTITUTION_COUNTRY_CODE_REQUIRED", diagnostics);
        Require(draft.JurisdictionCode, "jurisdictionCode", "INSTITUTION_JURISDICTION_REQUIRED", diagnostics);
        Require(draft.DefaultLanguage, "defaultLanguage", "INSTITUTION_DEFAULT_LANGUAGE_REQUIRED", diagnostics);
        Require(draft.TimeZone, "timeZone", "INSTITUTION_TIME_ZONE_REQUIRED", diagnostics);

        if (!string.IsNullOrWhiteSpace(draft.OfficialName) && draft.OfficialName.Length > 250)
        {
            diagnostics.Add(Error("INSTITUTION_OFFICIAL_NAME_TOO_LONG", "Official name cannot exceed 250 characters.", "$.officialName"));
        }

        if (!string.IsNullOrWhiteSpace(draft.CountryCode) &&
            (draft.CountryCode.Length != 2 || draft.CountryCode.Any(character => character is < 'A' or > 'Z')))
        {
            diagnostics.Add(Error("INSTITUTION_COUNTRY_CODE_INVALID", "Country code must be two uppercase letters.", "$.countryCode"));
        }

        if (!string.IsNullOrWhiteSpace(draft.DefaultLanguage))
        {
            try
            {
                _ = CultureInfo.GetCultureInfo(draft.DefaultLanguage);
            }
            catch (CultureNotFoundException)
            {
                diagnostics.Add(Error("INSTITUTION_LANGUAGE_INVALID", "Default language must be a supported culture tag.", "$.defaultLanguage"));
            }
        }

        if (!string.IsNullOrWhiteSpace(draft.TimeZone))
        {
            try
            {
                _ = TimeZoneInfo.FindSystemTimeZoneById(draft.TimeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                diagnostics.Add(Error("INSTITUTION_TIME_ZONE_INVALID", "Time zone must be a recognized IANA or platform time-zone ID.", "$.timeZone"));
            }
            catch (InvalidTimeZoneException)
            {
                diagnostics.Add(Error("INSTITUTION_TIME_ZONE_INVALID", "Time zone definition is invalid.", "$.timeZone"));
            }
        }

        return diagnostics;
    }

    private static void Require(
        string? value,
        string path,
        string code,
        ICollection<ConfigurationDiagnostic> diagnostics)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            diagnostics.Add(Error(code, $"A non-empty '{path}' value is required.", $"$.{path}"));
        }
    }

    private static InstitutionSetupResult Conflict(string message) =>
        new(false, null, [Error("INSTITUTION_PROFILE_ALREADY_EXISTS", message)]);

    private static ConfigurationDiagnostic Error(string code, string message, string? path = null) =>
        new(code, message, "error", path);
}
