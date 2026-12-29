using System.Text.Json;
using SocialInsurance.Platform.Abstractions.Configuration;

namespace SocialInsurance.Platform.Application.Configuration;

public interface IConfigurationPayloadValidator
{
    bool Supports(string packageType, string schemaVersion);

    IReadOnlyCollection<ConfigurationDiagnostic> Validate(JsonElement payload);
}
