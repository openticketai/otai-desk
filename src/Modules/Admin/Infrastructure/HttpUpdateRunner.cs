using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed class HttpUpdateRunner(HttpClient http) : IUpdateRunner
{
    public Task<UpdateStatus> Status() => Call("status");

    public Task<UpdateStatus> Trigger() => Call("update");

    private async Task<UpdateStatus> Call(string path)
    {
        var baseUrl = Environment.GetEnvironmentVariable("OTAI_DESK_UPDATER_URL");
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            if (path == "update")
            {
                throw new OtaiDeskRejectedException("Update runner is not configured.");
            }
            return new UpdateStatus("unavailable", "Update runner is not configured.");
        }
        try
        {
            using var response = path == "update"
                ? await http.PostAsync(new Uri(new Uri(baseUrl.TrimEnd('/') + "/"), "update"), new StringContent(""))
                : await http.GetAsync(new Uri(new Uri(baseUrl.TrimEnd('/') + "/"), "status"));
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new OtaiDeskRejectedException(string.IsNullOrWhiteSpace(body) ? "Update runner rejected the request." : body.Trim());
            }
            var lines = body.Replace("\r", "", StringComparison.Ordinal).Split('\n', 2);
            var state = lines[0].Trim();
            var detail = lines.Length == 2 ? lines[1].Trim() : "";
            if (state.Length == 0)
            {
                throw new OtaiDeskRejectedException("Update runner returned an empty status.");
            }
            return new UpdateStatus(state, detail);
        }
        catch (OtaiDeskRejectedException)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
        {
            if (path == "update")
            {
                throw new OtaiDeskRejectedException("Update runner did not answer.");
            }
            return new UpdateStatus("unavailable", "Update runner did not answer.");
        }
    }
}
