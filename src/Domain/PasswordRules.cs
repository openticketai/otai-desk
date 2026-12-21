using System.Security.Cryptography;

namespace OtaiDesk.Domain;

public sealed record PasswordPolicyItem(int MinLength, bool Upper, bool Lower, bool Digit, bool Symbol);

public static class PasswordRules
{
    public const int Iterations = 210_000;
    public static readonly PasswordPolicyItem Default = new(12, true, true, true, true);

    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{}:,.?";

    public static PasswordPolicyItem RequirePolicy(PasswordPolicyItem policy)
    {
        if (policy.MinLength is < 8 or > 128)
        {
            throw new OtaiDeskRejectedException("Minimum length must be from 8 to 128");
        }
        return policy;
    }

    public static string RequireUsername(string? raw)
    {
        var username = raw?.Trim() ?? "";
        if (username.Length is < 1 or > 64 || username.Any(char.IsWhiteSpace))
        {
            throw new OtaiDeskRejectedException("Username must be 1 to 64 characters without spaces");
        }
        return username;
    }

    public static void RequirePassword(string password, PasswordPolicyItem policy)
    {
        if (password.Length < policy.MinLength)
        {
            throw new OtaiDeskRejectedException($"Password must be at least {policy.MinLength} characters");
        }
        if (policy.Upper && !password.Any(static c => c is >= 'A' and <= 'Z'))
        {
            throw new OtaiDeskRejectedException("Password must include an uppercase letter");
        }
        if (policy.Lower && !password.Any(static c => c is >= 'a' and <= 'z'))
        {
            throw new OtaiDeskRejectedException("Password must include a lowercase letter");
        }
        if (policy.Digit && !password.Any(static c => c is >= '0' and <= '9'))
        {
            throw new OtaiDeskRejectedException("Password must include a number");
        }
        if (policy.Symbol && !password.Any(static c => Symbols.Contains(c)))
        {
            throw new OtaiDeskRejectedException("Password must include a symbol");
        }
    }

    public static string Generate(PasswordPolicyItem policy)
    {
        var classes = Classes(policy);
        var alphabet = classes.Count == 0 ? Upper + Lower + Digits + Symbols : string.Concat(classes);
        var length = Math.Max(policy.MinLength, classes.Count);
        var chars = new char[length];
        for (var i = 0; i < classes.Count; i++)
        {
            chars[i] = classes[i][RandomNumberGenerator.GetInt32(classes[i].Length)];
        }
        for (var i = classes.Count; i < length; i++)
        {
            chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
        }
        for (var i = chars.Length - 1; i > 0; i--)
        {
            var swap = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[swap]) = (chars[swap], chars[i]);
        }
        var password = new string(chars);
        RequirePassword(password, policy);
        return password;
    }

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Matches(string stored, string password)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out var iterations))
        {
            return false;
        }
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static List<string> Classes(PasswordPolicyItem policy)
    {
        var classes = new List<string>();
        if (policy.Upper)
        {
            classes.Add(Upper);
        }
        if (policy.Lower)
        {
            classes.Add(Lower);
        }
        if (policy.Digit)
        {
            classes.Add(Digits);
        }
        if (policy.Symbol)
        {
            classes.Add(Symbols);
        }
        return classes;
    }
}
