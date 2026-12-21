using System.Security.Cryptography;
using System.Text;

namespace OtaiDesk.Modules.Events.Domain;

public static class EventSignature
{
    public static string Sign(byte[] secret, long timestamp, string body)
    {
        var mac = HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes($"{timestamp}.{body}"));
        return "v1=" + Convert.ToHexString(mac).ToLowerInvariant();
    }
}
