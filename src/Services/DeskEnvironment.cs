using Microsoft.Extensions.Hosting;
using OtaiDesk.Domain;

namespace OtaiDesk.Services;

public interface IDeskEnvironment
{
    bool IsDevelopment { get; }
}

public sealed class HostDeskEnvironment(IHostEnvironment host) : IDeskEnvironment
{
    public bool IsDevelopment => host.IsDevelopment();
}

public static class DeskEnvironmentGuard
{
    public static void RequireDevelopment(this IDeskEnvironment mode)
    {
        if (!mode.IsDevelopment)
        {
            throw new OtaiDeskRejectedException("Examples are available in development only");
        }
    }
}
