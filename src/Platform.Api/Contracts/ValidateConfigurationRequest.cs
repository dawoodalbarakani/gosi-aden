using System.Text.Json;

namespace SocialInsurance.Platform.Api.Contracts;

public sealed record ValidateConfigurationRequest(
    string PackageType,
    int Version,
    string SchemaVersion,
    DateTimeOffset? EffectiveFrom,
    DateTimeOffset? EffectiveTo,
    JsonElement Payload);
