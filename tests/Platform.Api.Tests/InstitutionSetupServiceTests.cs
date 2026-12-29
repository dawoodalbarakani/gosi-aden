using SocialInsurance.Platform.Abstractions.Institution;
using SocialInsurance.Platform.Application.Institution;
using Xunit;

namespace Platform.Api.Tests;

public sealed class InstitutionSetupServiceTests
{
    [Fact]
    public async Task Rejects_invalid_country_code_without_writing()
    {
        var store = new FakeInstitutionProfileStore();
        var service = new InstitutionSetupService(store);

        var result = await service.CreateDraftAsync(new InstitutionProfileDraft(
            "Synthetic Institution", null, "zz", "TEST", "ar", "UTC"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, x => x.Code == "INSTITUTION_COUNTRY_CODE_INVALID");
        Assert.Equal(0, store.CreateCalls);
    }

    [Fact]
    public async Task Rejects_a_second_institution_profile()
    {
        var store = new FakeInstitutionProfileStore { Existing = CreateSummary() };
        var service = new InstitutionSetupService(store);

        var result = await service.CreateDraftAsync(CreateDraft());

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, x => x.Code == "INSTITUTION_PROFILE_ALREADY_EXISTS");
        Assert.Equal(0, store.CreateCalls);
    }

    [Fact]
    public async Task Creates_a_draft_after_all_configuration_fields_validate()
    {
        var store = new FakeInstitutionProfileStore();
        var service = new InstitutionSetupService(store);

        var result = await service.CreateDraftAsync(CreateDraft());

        Assert.True(result.IsValid);
        Assert.NotNull(result.Profile);
        Assert.Equal("draft", result.Profile.Status);
        Assert.Equal(1, store.CreateCalls);
    }

    private static InstitutionProfileDraft CreateDraft() =>
        new("Synthetic Institution", "Synthetic", "ZZ", "TEST", "ar", "UTC");

    private static InstitutionProfileSummary CreateSummary() =>
        new(Guid.NewGuid(), "Existing Institution", null, "ZZ", "TEST", "ar", "UTC", 1, "draft");

    private sealed class FakeInstitutionProfileStore : IInstitutionProfileStore
    {
        public InstitutionProfileSummary? Existing { get; init; }
        public int CreateCalls { get; private set; }

        public Task<InstitutionProfileSummary?> GetAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Existing);

        public Task<InstitutionProfileSummary> CreateDraftAsync(
            InstitutionProfileDraft draft,
            CancellationToken cancellationToken = default)
        {
            CreateCalls++;
            return Task.FromResult(new InstitutionProfileSummary(
                Guid.NewGuid(), draft.OfficialName, draft.ShortName, draft.CountryCode,
                draft.JurisdictionCode, draft.DefaultLanguage, draft.TimeZone, 1, "draft"));
        }
    }
}
