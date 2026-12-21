using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace OtaiDesk.UiTests;

internal static class DeskWalk
{
    private const string BiggerFontScript = """
        const style = document.createElement('style');
        style.textContent = 'html { font-size: 22px !important; }';
        document.documentElement.appendChild(style);
        """;

    public static async Task Run(string baseUrl, string user, string password, DeskUiProfile profile)
    {
        var root = ProjectDirectory();
        var shotDir = Path.Combine(root, "artifacts", profile.Name, "screenshots");
        var videoDir = Path.Combine(root, "artifacts", profile.Name, "video");
        Directory.CreateDirectory(shotDir);
        Directory.CreateDirectory(videoDir);

        var headed = string.Equals(Environment.GetEnvironmentVariable("OTAI_DESK_UI_HEADED"), "1", StringComparison.Ordinal);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = !headed,
            SlowMo = profile.SlowMo,
        });
        await using var context = await browser.NewContextAsync(ContextOptions(baseUrl, profile, videoDir));
        if (profile.BiggerFonts)
        {
            await context.AddInitScriptAsync(BiggerFontScript);
        }

        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(20_000);
        page.SetDefaultNavigationTimeout(45_000);
        Assertions.SetDefaultExpectTimeout(20_000);
        var video = page.Video;
        try
        {
            await Walk(page, user, password, profile, shotDir);
        }
        finally
        {
            await context.CloseAsync();
            await KeepWalkVideo(video, videoDir);
        }
    }

    private static BrowserNewContextOptions ContextOptions(string baseUrl, DeskUiProfile profile, string videoDir)
    {
        var size = new ViewportSize { Width = profile.Width, Height = profile.Height };
        return new BrowserNewContextOptions
        {
            BaseURL = baseUrl.TrimEnd('/') + "/",
            ViewportSize = size,
            HasTouch = profile.Touch,
            IsMobile = profile.Touch,
            Locale = "en-US",
            IgnoreHTTPSErrors = true,
            RecordVideoDir = videoDir,
            RecordVideoSize = new RecordVideoSize { Width = profile.Width, Height = profile.Height },
        };
    }

    private static async Task Walk(IPage page, string user, string password, DeskUiProfile profile, string shotDir)
    {
        await page.GotoAsync("/");
        await SignIn(page, user, password);
        await Pause(profile);
        await UseEnglish(page);
        var desk = page.GetByRole(AriaRole.Navigation, new() { Name = "Desk", Exact = true });
        await Assertions.Expect(desk).ToBeVisibleAsync();

        await OpenNav(page, desk, "Dashboard", profile, shotDir);
        await OpenNav(page, desk, "Tickets", profile, shotDir);
        await CreateTicket(page, profile, shotDir);

        var deskNames = await LinkNames(desk);
        if (!deskNames.Contains("Knowledge", StringComparer.Ordinal))
        {
            await OpenPath(page, "/knowledge", "Knowledge", profile, shotDir);
        }

        foreach (var name in deskNames)
        {
            if (name is "Dashboard" or "Tickets")
            {
                continue;
            }

            await OpenNav(page, desk, name, profile, shotDir);
        }

        var admin = page.GetByRole(AriaRole.Navigation, new() { Name = "Admin", Exact = true });
        if (await admin.CountAsync() > 0)
        {
            foreach (var name in await LinkNames(admin))
            {
                await OpenNav(page, admin, name, profile, shotDir);
            }
        }

        await Pause(profile);
        await page.GetByRole(AriaRole.Link, new() { Name = "Personal settings", Exact = true }).ClickAsync();
        await Assertions.Expect(Heading(page, "Personal settings")).ToBeVisibleAsync();
        await Shoot(page, shotDir, "personal-settings");
    }

    private static async Task SignIn(IPage page, string user, string password)
    {
        var signedIn = page.Locator("a.avatar");
        var username = page.GetByLabel("Username", new() { Exact = true })
            .Or(page.GetByLabel("Username or email", new() { Exact = true }));
        await signedIn.Or(username).WaitForAsync(new() { Timeout = 45_000 });
        if (await signedIn.IsVisibleAsync())
        {
            return;
        }

        await username.FillAsync(user);
        await page.GetByLabel("Password", new() { Exact = true }).FillAsync(password);
        var signIn = page.GetByRole(AriaRole.Button, new() { Name = "Sign In", Exact = true })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Sign in", Exact = true }));
        await signIn.ClickAsync();
        await signedIn.WaitForAsync(new() { Timeout = 45_000 });
    }

    private static async Task UseEnglish(IPage page)
    {
        await page.GotoAsync("/settings");
        await page.Locator("details.lang > summary").ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "English", Exact = true }).ClickAsync();
        await Assertions.Expect(page.Locator("details.lang > summary")).ToContainTextAsync("English");
    }

    private static async Task CreateTicket(IPage page, DeskUiProfile profile, string shotDir)
    {
        var title = "UI walk " + DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var createLink = page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Link, new() { Name = "Create", Exact = true });
        await Pause(profile);
        if (await createLink.CountAsync() > 0)
        {
            await createLink.ClickAsync();
        }
        else
        {
            await page.GotoAsync("/tickets/new");
        }

        await Assertions.Expect(Heading(page, "New ticket")).ToBeVisibleAsync();
        await Fill(page, "Title", title, profile);
        await Fill(page, "Status", "open", profile);
        await Fill(page, "Queue", "Network", profile);
        await Fill(page, "Priority", "high", profile);
        await Fill(page, "Type", "incident", profile);
        await Fill(page, "Service", "vpn", profile);
        await FillDescription(page, profile);
        await Shoot(page, shotDir, "new-ticket");

        await Pause(profile);
        await page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Button, new() { Name = "Create", Exact = true }).ClickAsync();

        var opened = Heading(page, title);
        var rejected = page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Paragraph);
        await Assertions.Expect(opened.Or(rejected)).ToBeVisibleAsync();
        if (await opened.IsVisibleAsync())
        {
            await Assertions.Expect(page).ToHaveURLAsync(new Regex(".*/tickets/[0-9a-fA-F-]{36}$"));
            await Shoot(page, shotDir, "ticket");
            return;
        }

        var message = (await rejected.First.InnerTextAsync()).Trim();
        if (message.Length == 0)
        {
            throw new InvalidOperationException("Create stayed on New ticket and showed no message.");
        }

        await Assertions.Expect(rejected.First).ToContainTextAsync(message);
        await Shoot(page, shotDir, "new-ticket-rejected");
    }

    private static async Task Fill(IPage page, string label, string value, DeskUiProfile profile)
    {
        await Pause(profile);
        var field = page.GetByLabel(label, new() { Exact = true });
        await field.FillAsync(value);
        await Assertions.Expect(field).ToHaveValueAsync(value);
    }

    private static async Task FillDescription(IPage page, DeskUiProfile profile)
    {
        var description = page.GetByLabel("Description", new() { Exact = true });
        try
        {
            await description.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 3_000 });
        }
        catch (TimeoutException)
        {
            return;
        }

        await Pause(profile);
        await description.FillAsync("Opened by the Desk UI walk.");
        await Assertions.Expect(description).ToHaveValueAsync("Opened by the Desk UI walk.");
    }

    private static async Task OpenNav(IPage page, ILocator nav, string name, DeskUiProfile profile, string shotDir)
    {
        await Pause(profile);
        await nav.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }).ClickAsync();
        await Assertions.Expect(Heading(page, name)).ToBeVisibleAsync();
        await Shoot(page, shotDir, Slug(name));
    }

    private static async Task OpenPath(IPage page, string path, string heading, DeskUiProfile profile, string shotDir)
    {
        await Pause(profile);
        await page.GotoAsync(path);
        await Assertions.Expect(Heading(page, heading)).ToBeVisibleAsync();
        await Shoot(page, shotDir, Slug(heading));
    }

    private static ILocator Heading(IPage page, string name) =>
        page.GetByRole(AriaRole.Heading, new() { Level = 1, Name = name, Exact = true });

    private static async Task<IReadOnlyList<string>> LinkNames(ILocator nav)
    {
        var links = nav.GetByRole(AriaRole.Link);
        var count = await links.CountAsync();
        var names = new List<string>(count);
        for (var index = 0; index < count; index++)
        {
            names.Add((await links.Nth(index).InnerTextAsync()).Trim());
        }

        return names;
    }

    private static async Task Shoot(IPage page, string shotDir, string file)
    {
        await page.ScreenshotAsync(new() { Path = Path.Combine(shotDir, file + ".png"), FullPage = true });
    }

    private static async Task Pause(DeskUiProfile profile)
    {
        if (profile.PauseMs > 0)
        {
            await Task.Delay(profile.PauseMs);
        }
    }

    private static async Task KeepWalkVideo(IVideo? video, string videoDir)
    {
        if (video is null)
        {
            return;
        }

        var target = Path.Combine(videoDir, "walk.webm");
        await video.SaveAsAsync(target);
        foreach (var extra in Directory.EnumerateFiles(videoDir, "*.webm"))
        {
            if (!string.Equals(Path.GetFullPath(extra), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(extra);
            }
        }
    }

    private static string Slug(string name)
    {
        var chars = name.ToLowerInvariant().Select(ch => char.IsAsciiLetterOrDigit(ch) ? ch : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--", StringComparison.Ordinal))
        {
            slug = slug.Replace("--", "-", StringComparison.Ordinal);
        }

        return slug.Trim('-');
    }

    private static string ProjectDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "OtaiDesk.UiTests.csproj")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("OtaiDesk.UiTests.csproj was not found above the test output.");
    }
}
