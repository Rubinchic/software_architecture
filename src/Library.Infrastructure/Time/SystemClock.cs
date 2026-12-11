using Library.Application.Common;

namespace Library.Infrastructure.Time;

/// <summary>Реалізація абстракції часу на основі системного годинника (локальний час бібліотеки).</summary>
public sealed class SystemClock(TimeProvider timeProvider) : IClock
{
    public DateTime Now => timeProvider.GetLocalNow().DateTime;
}
