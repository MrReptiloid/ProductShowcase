using System;
using System.Threading;

namespace ProductShowcase.Abstractions;

public interface ICarouselLoopService
{
    void StartLoop(Action onTick, TimeSpan interval, CancellationToken cancellationToken);
    void ResetInterval();
}