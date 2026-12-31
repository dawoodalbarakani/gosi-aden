using SocialInsurance.Platform.Abstractions.Organization;

namespace SocialInsurance.Platform.Application.Organization;

public sealed record OrganizationUnitResult(
    bool Succeeded, OrganizationUnitSummary? Unit, IReadOnlyDictionary<string, string[]> Errors);

public sealed class OrganizationUnitService(IOrganizationUnitStore store)
{
    public Task<IReadOnlyList<OrganizationUnitSummary>> ListAsync(CancellationToken cancellationToken = default) =>
        store.ListAsync(cancellationToken);

    public Task<OrganizationUnitSummary?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        id == Guid.Empty ? Task.FromResult<OrganizationUnitSummary?>(null) : store.GetAsync(id, cancellationToken);

    public async Task<OrganizationUnitResult> CreateAsync(
        OrganizationUnitDraft draft, CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string[]>();
        var code = draft.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        var name = draft.Name?.Trim() ?? string.Empty;
        var type = draft.UnitTypeCode?.Trim().ToUpperInvariant() ?? string.Empty;
        if (code.Length is < 2 or > 40 || code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-' && c != '_'))
            errors["code"] = ["Code must be 2–40 characters using letters, digits, hyphens or underscores."];
        if (name.Length is < 2 or > 160)
            errors["name"] = ["Name must be 2–160 characters."];
        if (type.Length is < 2 or > 40 || type.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-' && c != '_'))
            errors["unitTypeCode"] = ["Unit type code must be 2–40 alphanumeric characters, hyphens or underscores."];
        if (draft.EffectiveTo is not null && draft.EffectiveTo < draft.EffectiveFrom)
            errors["effectiveTo"] = ["Effective-to date cannot precede effective-from date."];
        if (errors.Count > 0)
            return new(false, null, errors);

        try
        {
            var unit = await store.CreateAsync(draft with { Code = code, Name = name, UnitTypeCode = type }, cancellationToken);
            return new(true, unit, errors);
        }
        catch (InvalidOperationException exception)
        {
            return new(false, null, new Dictionary<string, string[]> { ["organization"] = [exception.Message] });
        }
    }
}
