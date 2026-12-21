using Xunit;

namespace OtaiDesk.UiTests;

public sealed class DeskWalkTests
{
    [Fact]
    public async Task Walks_the_desk_when_a_base_url_is_set()
    {
        var url = Environment.GetEnvironmentVariable("OTAI_DESK_URL");
        if (string.IsNullOrWhiteSpace(url))
        {
            return;
        }

        var user = Environment.GetEnvironmentVariable("OTAI_DESK_UI_USER");
        var password = Environment.GetEnvironmentVariable("OTAI_DESK_UI_PASSWORD");
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Set OTAI_DESK_UI_USER and OTAI_DESK_UI_PASSWORD. See README.md.");
        }

        var profileName = Environment.GetEnvironmentVariable("OTAI_DESK_UI_PROFILE");
        var profile = DeskUiProfile.Parse(string.IsNullOrWhiteSpace(profileName) ? "normal" : profileName.Trim());
        await DeskWalk.Run(url.Trim(), user, password, profile);
    }
}
