using Microsoft.EntityFrameworkCore;
using SocialInsurance.Platform.Infrastructure.Persistence;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;
using Xunit;

namespace Platform.Api.Tests;

public sealed class PostgreSqlMigrationTests
{
    [Fact]
    public async Task Initial_migration_applies_and_database_rejects_a_second_institution_profile()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Platform");
        Assert.False(string.IsNullOrWhiteSpace(connectionString),
            "The PostgreSQL CI service must provide ConnectionStrings__Platform.");

        var options = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var context = new PlatformDbContext(options);
        await context.Database.MigrateAsync();

        var installation = new InstallationRecord
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTimeOffset.UtcNow,
            ProductVersion = "0.1.0",
            Environment = "test",
            LifecycleState = "unprovisioned"
        };

        context.Installations.Add(installation);
        context.InstitutionProfiles.Add(CreateProfile(installation.Id));
        await context.SaveChangesAsync();

        await using (var duplicateProfileContext = new PlatformDbContext(options))
        {
            duplicateProfileContext.InstitutionProfiles.Add(CreateProfile(installation.Id));
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateProfileContext.SaveChangesAsync());
        }

        await using var secondContext = new PlatformDbContext(options);
        secondContext.Installations.Add(new InstallationRecord
        {
            Id = Guid.NewGuid(),
            SingletonKey = 1,
            CreatedAt = DateTimeOffset.UtcNow,
            ProductVersion = "0.1.0",
            Environment = "test",
            LifecycleState = "unprovisioned"
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => secondContext.SaveChangesAsync());

        var employerNumber = $"TEST-{Guid.NewGuid():N}";
        var identifierValue = $"TAX-{Guid.NewGuid():N}";
        await using (var employerContext = new PlatformDbContext(options))
        {
            await employerContext.Employers.AddAsync(new EmployerRecord
            {
                Id = Guid.NewGuid(),
                EmployerNumber = employerNumber,
                LegalName = "Synthetic Employer",
                EntityTypeCode = "COMPANY",
                CountryCode = "ZZ",
                JurisdictionCode = "TEST",
                Status = "pending_review",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                Identifiers =
                [
                    new EmployerIdentifierRecord
                    {
                        Id = Guid.NewGuid(),
                        IssuingCountryCode = "ZZ",
                        IdentifierTypeCode = "TAX_ID",
                        IdentifierValue = identifierValue,
                        IsPrimary = true,
                        CreatedAt = DateTimeOffset.UtcNow
                    }
                ]
            });
            await employerContext.SaveChangesAsync();
        }

        await using (var duplicateNumberContext = new PlatformDbContext(options))
        {
            duplicateNumberContext.Employers.Add(new EmployerRecord
            {
                Id = Guid.NewGuid(),
                EmployerNumber = employerNumber,
                LegalName = "Duplicate Number Employer",
                EntityTypeCode = "COMPANY",
                CountryCode = "ZZ",
                JurisdictionCode = "TEST",
                Status = "pending_review",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateNumberContext.SaveChangesAsync());
        }


        var insuredNumber = $"INS-{Guid.NewGuid():N}";
        var insuredIdentifier = $"NID-{Guid.NewGuid():N}";
        await using (var insuredContext = new PlatformDbContext(options))
        {
            insuredContext.InsuredPeople.Add(new InsuredPersonRecord
            {
                Id = Guid.NewGuid(), PersonNumber = insuredNumber, GivenName = "Synthetic",
                FamilyName = "Person", CountryCode = "ZZ", JurisdictionCode = "TEST",
                Status = "pending_review", CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow,
                Identifiers = [new InsuredIdentifierRecord { Id = Guid.NewGuid(), IssuingCountryCode = "ZZ",
                    IdentifierTypeCode = "NATIONAL_ID", IdentifierValue = insuredIdentifier, IsPrimary = true,
                    CreatedAt = DateTimeOffset.UtcNow }]
            });
            await insuredContext.SaveChangesAsync();
        }
        await using (var duplicateInsuredContext = new PlatformDbContext(options))
        {
            duplicateInsuredContext.InsuredPeople.Add(new InsuredPersonRecord { Id = Guid.NewGuid(),
                PersonNumber = insuredNumber, GivenName = "Duplicate", FamilyName = "Person",
                CountryCode = "ZZ", JurisdictionCode = "TEST", Status = "pending_review",
                CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow });
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateInsuredContext.SaveChangesAsync());
        }
        await using (var duplicateInsuredIdentifierContext = new PlatformDbContext(options))
        {
            duplicateInsuredIdentifierContext.InsuredPeople.Add(new InsuredPersonRecord { Id = Guid.NewGuid(),
                PersonNumber = $"INS-{Guid.NewGuid():N}", GivenName = "Duplicate", FamilyName = "Identifier",
                CountryCode = "ZZ", JurisdictionCode = "TEST", Status = "pending_review",
                CreatedAt = DateTimeOffset.UtcNow, UpdatedAt = DateTimeOffset.UtcNow,
                Identifiers = [new InsuredIdentifierRecord { Id = Guid.NewGuid(), IssuingCountryCode = "ZZ",
                    IdentifierTypeCode = "NATIONAL_ID", IdentifierValue = insuredIdentifier, IsPrimary = true,
                    CreatedAt = DateTimeOffset.UtcNow }] });
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateInsuredIdentifierContext.SaveChangesAsync());
        }

        await using (var duplicateIdentifierContext = new PlatformDbContext(options))
        {
            duplicateIdentifierContext.Employers.Add(new EmployerRecord
            {
                Id = Guid.NewGuid(),
                EmployerNumber = $"TEST-{Guid.NewGuid():N}",
                LegalName = "Duplicate Identifier Employer",
                EntityTypeCode = "COMPANY",
                CountryCode = "ZZ",
                JurisdictionCode = "TEST",
                Status = "pending_review",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                Identifiers =
                [
                    new EmployerIdentifierRecord
                    {
                        Id = Guid.NewGuid(),
                        IssuingCountryCode = "ZZ",
                        IdentifierTypeCode = "TAX_ID",
                        IdentifierValue = identifierValue,
                        IsPrimary = true,
                        CreatedAt = DateTimeOffset.UtcNow
                    }
                ]
            });
            await Assert.ThrowsAsync<DbUpdateException>(() => duplicateIdentifierContext.SaveChangesAsync());
        }
    }

    private static InstitutionProfileRecord CreateProfile(Guid installationId) => new()
    {
        Id = Guid.NewGuid(),
        InstallationId = installationId,
        OfficialName = "Synthetic Social Insurance Institution",
        CountryCode = "ZZ",
        JurisdictionCode = "TEST",
        DefaultLanguage = "ar",
        TimeZone = "UTC",
        ProfileVersion = 1,
        Status = "draft",
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };
}
