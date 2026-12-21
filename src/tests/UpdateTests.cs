using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class UpdateTests
{
    [Fact]
    public async Task An_admin_saves_backup_settings_and_starts_an_update()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var runner = new RecordingRunner();
        using var gate = new DeskDbGate();
        var operations = new OperationUseCases(new OperationStore(app.Db), runner, gate);

        var first = await operations.Load(admin);
        Assert.Equal(86400, first.BackupIntervalSeconds);
        Assert.Equal(7, first.RetentionDays);

        var rejected = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => operations.Save(admin, 30, 7));
        Assert.Contains("60 seconds", rejected.Message);

        var saved = await operations.Save(admin, 3600, 14);
        var loaded = await operations.Load(admin);
        Assert.Equal(saved, loaded);

        var status = await operations.Trigger(admin);
        Assert.Equal("running", status.State);
        Assert.Equal("Update started.", status.Detail);
        Assert.Equal(1, runner.Triggers);
    }

    [Fact]
    public async Task A_missing_runner_does_not_report_a_started_update()
    {
        await using var app = await TestDesk.Start("desk");
        Environment.SetEnvironmentVariable("OTAI_DESK_UPDATER_URL", null);
        var admin = await app.ApiActor();
        using var gate = new DeskDbGate();
        var operations = new OperationUseCases(new OperationStore(app.Db), new HttpUpdateRunner(new HttpClient()), gate);

        var status = await operations.Status(admin);
        Assert.Equal("unavailable", status.State);
        Assert.Contains("not configured", status.Detail);

        var rejected = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => operations.Trigger(admin));
        Assert.Contains("not configured", rejected.Message);
    }

    private sealed class RecordingRunner : IUpdateRunner
    {
        public int Triggers { get; private set; }

        public Task<UpdateStatus> Status() => Task.FromResult(new UpdateStatus("idle", "Waiting."));

        public Task<UpdateStatus> Trigger()
        {
            Triggers++;
            return Task.FromResult(new UpdateStatus("running", "Update started."));
        }
    }
}
