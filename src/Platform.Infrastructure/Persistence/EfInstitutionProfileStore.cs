using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SocialInsurance.Platform.Abstractions.Institution;
using SocialInsurance.Platform.Infrastructure.Persistence.Entities;

namespace SocialInsurance.Platform.Infrastructure.Persistence;

public sealed class EfInstitutionProfileStore(PlatformDbContext dbContext) : IInstitutionProfileStore
{
    public async Task<InstitutionProfileSummary?> GetAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.InstitutionProfiles
            .AsNoTracking()
            .Select(profile => new InstitutionProfileSummary(
                profile.Id,
                profile.OfficialName,
                profile.ShortName,
                profile.CountryCode,
                profile.JurisdictionCode,
                profile.DefaultLanguage,
                profile.TimeZone,
                profile.ProfileVersion,
                profile.Status))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<InstitutionProfileSummary> CreateDraftAsync(
        InstitutionProfileDraft draft,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        if (await dbContext.InstitutionProfiles.AnyAsync(cancellationToken))
        {
            throw new InstitutionProfileConflictException("An institution profile already exists.");
        }

        var installation = await dbContext.Installations
            .SingleOrDefaultAsync(x => x.SingletonKey == 1, cancellationToken);

        if (installation is null)
        {
            installation = new InstallationRecord
            {
                Id = Guid.NewGuid(),
                SingletonKey = 1,
                ProductVersion = "0.1.0",
                Environment = "configured",
                LifecycleState = "provisioned",
                CreatedAt = DateTimeOffset.UtcNow
            };
            dbContext.Installations.Add(installation);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var now = DateTimeOffset.UtcNow;
        var profile = new InstitutionProfileRecord
        {
            Id = Guid.NewGuid(),
            InstallationId = installation.Id,
            OfficialName = draft.OfficialName.Trim(),
            ShortName = string.IsNullOrWhiteSpace(draft.ShortName) ? null : draft.ShortName.Trim(),
            CountryCode = draft.CountryCode,
            JurisdictionCode = draft.JurisdictionCode.Trim(),
            DefaultLanguage = draft.DefaultLanguage,
            TimeZone = draft.TimeZone,
            ProfileVersion = 1,
            Status = "draft",
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.InstitutionProfiles.Add(profile);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException postgresException &&
            postgresException.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.SerializationFailure)
        {
            throw new InstitutionProfileConflictException(
                "The installation already has an institution profile or was provisioned concurrently.");
        }

        return new InstitutionProfileSummary(
            profile.Id,
            profile.OfficialName,
            profile.ShortName,
            profile.CountryCode,
            profile.JurisdictionCode,
            profile.DefaultLanguage,
            profile.TimeZone,
            profile.ProfileVersion,
            profile.Status);
    }
}
