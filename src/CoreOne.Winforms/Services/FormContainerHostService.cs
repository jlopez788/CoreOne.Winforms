using Microsoft.Extensions.Hosting;

namespace CoreOne.Winforms.Services;

public class FormContainerHostService(IEnumerable<IHostedService> hostedServices) : IAsyncDisposable, IDisposable
{
    private readonly AToken Token = AToken.Create();
    private int Disposed;
    private int Stopped;

    public void Dispose()
    {
        if (Volatile.Read(ref Disposed) != 0)
            return;

        Task.Run(() => DisposeAsync().AsTask()).GetAwaiter().GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref Disposed, 1) != 0)
            return;

        if (Volatile.Read(ref Stopped) == 0)
            await Stop();

        await Token.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public ValueTask Initialize() => ExecuteHostedServices((p, ct) => p.StartAsync(ct), Token);

    public async ValueTask Stop()
    {
        if (Interlocked.Exchange(ref Stopped, 1) != 0)
            return;

        await ExecuteHostedServices((p, ct) => p.StopAsync(ct), Token);
    }

    private async ValueTask ExecuteHostedServices(Func<IHostedService, CancellationToken, Task> callback, CancellationToken cancellationToken)
    {
        if (hostedServices.Any())
        {
            var tasks = hostedServices.SelectArray(p => callback(p, cancellationToken));
            await Task.WhenAll(tasks);
        }
    }
}