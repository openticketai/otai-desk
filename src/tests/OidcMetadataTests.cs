using Xunit;

namespace OtaiDesk.Tests;

public sealed class OidcMetadataTests
{
    [Fact]
    public void Internal_http_discovery_does_not_require_https_metadata()
    {
        var required = OidcLogin.RequireHttpsMetadata(
            "https://demo.otai-desk.com/auth/realms/otai",
            "http://keycloak:8080/auth/realms/otai/.well-known/openid-configuration");
        Assert.False(required);
    }

    [Fact]
    public void A_public_https_authority_requires_https_metadata()
    {
        Assert.True(OidcLogin.RequireHttpsMetadata("https://demo.otai-desk.com/auth/realms/otai", null));
    }
}
