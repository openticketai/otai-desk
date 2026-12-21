using System.Threading.Tasks.Sources;

namespace OtaiDesk.Data;

// One Blazor circuit shares one DbContext. Two screens can load at once.
// The context rejects that. This gate lets the second screen wait.
// The depth lives in the caller's async flow. It is set when the caller
// receives the hold, not inside a nested async method that would drop it.
public sealed class DeskDbGate : IDisposable
{
    private readonly SemaphoreSlim semaphore = new(1, 1);
    private readonly AsyncLocal<int> depth = new();

    public ValueTask<IAsyncDisposable> EnterAsync()
    {
        if (depth.Value > 0)
        {
            depth.Value++;
            return new ValueTask<IAsyncDisposable>(new Hold(this, true));
        }

        var wait = semaphore.WaitAsync();
        if (wait.IsCompletedSuccessfully)
        {
            depth.Value++;
            return new ValueTask<IAsyncDisposable>(new Hold(this, false));
        }

        return new ValueTask<IAsyncDisposable>(new GateSource(this, wait), 0);
    }

    public void Dispose() => semaphore.Dispose();

    private Hold Entered()
    {
        depth.Value++;
        return new Hold(this, false);
    }

    private sealed class GateSource : IValueTaskSource<IAsyncDisposable>
    {
        private readonly DeskDbGate gate;
        private ManualResetValueTaskSourceCore<bool> core;

        public GateSource(DeskDbGate gate, Task wait)
        {
            this.gate = gate;
            if (wait.IsCompleted)
            {
                Finish(wait);
                return;
            }

            wait.ContinueWith(
                static (task, state) => ((GateSource)state!).Finish(task),
                this,
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }

        public IAsyncDisposable GetResult(short token)
        {
            core.GetResult(token);
            return gate.Entered();
        }

        public ValueTaskSourceStatus GetStatus(short token) => core.GetStatus(token);

        public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags) =>
            core.OnCompleted(continuation, state, token, flags);

        private void Finish(Task wait)
        {
            if (wait.IsFaulted)
            {
                core.SetException(wait.Exception.InnerException ?? wait.Exception);
            }
            else if (wait.IsCanceled)
            {
                core.SetException(new OperationCanceledException());
            }
            else
            {
                core.SetResult(true);
            }
        }
    }

    private sealed class Hold(DeskDbGate gate, bool reentrant) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            gate.depth.Value--;
            if (!reentrant)
            {
                gate.semaphore.Release();
            }

            return ValueTask.CompletedTask;
        }
    }
}
