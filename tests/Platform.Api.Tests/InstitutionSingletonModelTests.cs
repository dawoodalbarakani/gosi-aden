using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using Xunit;

namespace Platform.Api.Tests;

public sealed class InstitutionSingletonModelTests
{
    [Fact]
    public void Installation_model_enforces_one_installation_record()
    {
        using var context = CreateContext();
        var entity = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(InstallationRecord));
        Assert.NotNull(entity);

        var singletonIndex = Assert.Single(entity!.GetIndexes());
        Assert.True(singletonIndex.IsUnique);
        Assert.Equal(nameof(InstallationRecord.SingletonKey), Assert.Single(singletonIndex.Properties).Name);
        Assert.Contains(entity.GetCheckConstraints(), x =>
            x.Name == "ck_installation_singleton_key" && x.Sql == "singleton_key = 1");
    }

    [Fact]
    public void Institution_profile_model_enforces_one_profile_per_installation()
    {
        using var context = CreateContext();
        var entity = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(InstitutionProfileRecord));
        Assert.NotNull(entity);

        var profileIndex = Assert.Single(entity!.GetIndexes());
        Assert.True(profileIndex.IsUnique);
        Assert.Equal(nameof(InstitutionProfileRecord.InstallationId), Assert.Single(profileIndex.Properties).Name);
    }

    private static PlatformDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql("Host=localhost;Database=social_insurance;Username=ci;Password=ci")
            .Options;
        return new PlatformDbContext(options);
    }
}
