namespace OtaiDesk.UiTests;

internal sealed record DeskUiProfile(string Name, int Width, int Height, bool Touch, bool BiggerFonts, float SlowMo, int PauseMs)
{
    public static DeskUiProfile Parse(string name) => name switch
    {
        "normal" => new("normal", 1280, 720, false, false, 0, 0),
        "large" => new("large", 1920, 1080, false, false, 0, 0),
        "laptop" => new("laptop", 1440, 900, false, false, 0, 0),
        "smartphone" => new("smartphone", 390, 844, true, false, 0, 0),
        "laptop-bigger-fonts" => new("laptop-bigger-fonts", 1440, 900, false, true, 0, 0),
        "laptop-bigger-fonts-slower" => new("laptop-bigger-fonts-slower", 1440, 900, false, true, 700, 900),
        _ => throw new InvalidOperationException(
            $"Unknown OTAI_DESK_UI_PROFILE '{name}'. Use normal, large, laptop, smartphone, laptop-bigger-fonts, or laptop-bigger-fonts-slower."),
    };
}
