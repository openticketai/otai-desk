using System.Security.Cryptography;
using System.Text;

namespace OtaiDesk.Modules.Events.Infrastructure;

public static class SigningSecretBox
{
    public static (byte[] Nonce, byte[] Cipher) Seal(string key, byte[] secret)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var cipher = new byte[secret.Length + 16];
        using var aes = new AesGcm(Key(key), 16);
        aes.Encrypt(nonce, secret, cipher.AsSpan(0, secret.Length), cipher.AsSpan(secret.Length));
        return (nonce, cipher);
    }

    public static byte[] Open(string key, byte[] nonce, byte[] cipher)
    {
        var secret = new byte[cipher.Length - 16];
        using var aes = new AesGcm(Key(key), 16);
        aes.Decrypt(nonce, cipher.AsSpan(0, secret.Length), cipher.AsSpan(secret.Length), secret);
        return secret;
    }

    private static byte[] Key(string key) => HKDF.DeriveKey(HashAlgorithmName.SHA256, Encoding.UTF8.GetBytes(key), 32, info: "otai-desk-webhook"u8.ToArray());
}
