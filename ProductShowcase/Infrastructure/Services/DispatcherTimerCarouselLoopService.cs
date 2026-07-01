using System;
using System.Threading;
using Avalonia.Threading;
using ProductShowcase.Abstractions;

namespace ProductShowcase.Infrastructure.Services;

public class DispatcherTimerCarouselLoopService : ICarouselLoopService
{
    private DispatcherTimer? _timer;

    public void StartLoop(Action onTick, TimeSpan interval, CancellationToken cancellationToken)
    {
        _timer?.Stop();
        _timer = new DispatcherTimer { Interval = interval };
        _timer.Tick += (_, _) => onTick();
        cancellationToken.Register(_timer.Stop);
        _timer.Start();
    }

    public void ResetInterval()
    {
        if (_timer is null) return;
        _timer.Stop();
        _timer.Start();
    }
}
