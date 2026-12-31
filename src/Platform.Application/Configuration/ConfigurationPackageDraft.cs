using System.Text.Json;

namespace SocialInsurance.Platform.Application.Configuration;

public sealed record ConfigurationPackageDraft(
    string PackageType,
    int Version,
    string SchemaVersion,
    DateTimeOffset? EffectiveFrom,
    DateTimeOffset? EffectiveTo,
    JsonElement Payload);
