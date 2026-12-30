using SocialInsurance.Platform.Infrastructure.Identity;
using Xunit;

namespace Platform.Api.Tests;

public sealed class IdentityAuditSummaryTests
{
    [Fact]
    public void Summary_keeps_only_explicitly_allowlisted_fields()
    {
        var json = IdentityAuditSummary.Serialize(new Dictionary<string, string?>
        {
            ["displayName"] = "Sample User",
            ["isEnabled"] = "false",
            ["password"] = "never-store-this",
            ["access_token"] = "never-store-this",
            ["refreshToken"] = "never-store-this",
            ["email"] = "not-approved-for-audit"
        });

        Assert.Contains("displayName", json);
        Assert.Contains("isEnabled", json);
        Assert.DoesNotContain("never-store-this", json);
        Assert.DoesNotContain("password", json);
        Assert.DoesNotContain("access_token", json);
        Assert.DoesNotContain("refreshToken", json);
        Assert.DoesNotContain("email", json);
    }

    [Fact]
    public void Summary_rejects_overlong_allowlisted_values()
    {
        var changes = new Dictionary<string, string?> { ["displayName"] = new string('x', 513) };

        Assert.Throws<ArgumentException>(() => IdentityAuditSummary.Serialize(changes));
    }
}
