using System.Text.Json;

namespace SocialInsurance.Platform.Infrastructure.Identity;

public static class IdentityAuditSummary
{
    private static readonly HashSet<string> AllowedKeys = new(StringComparer.Ordinal)
    {
        "displayName",
        "isEnabled",
        "roleName",
        "permissionKey",
        "scopeType",
        "scopeId",
        "externalIssuerHash",
        "accountStatus"
    };

    public static string Serialize(IReadOnlyDictionary<string, string?> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);

        var safe = new SortedDictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (key, value) in changes)
        {
            if (!AllowedKeys.Contains(key) || value is null)
            {
                continue;
            }

            if (value.Length > 512)
            {
                throw new ArgumentException($"Audit value for '{key}' exceeds 512 characters.", nameof(changes));
            }

            safe[key] = value;
        }

        return JsonSerializer.Serialize(safe);
    }
}
