using Library.Application.Reporting;

namespace Library.Infrastructure.Reporting;

public sealed class InMemoryStatisticsStore : IStatisticsWriter, IStatisticsReader
{
    private readonly Lock _lock = new();
    private LibraryStatistics _current = new(0, 0, 0, 0, 0, 0m);

    public void Update(Func<LibraryStatistics, LibraryStatistics> change)
    {
        lock (_lock) _current = change(_current);
    }

    public LibraryStatistics Get()
    {
        lock (_lock) return _current;
    }
}
