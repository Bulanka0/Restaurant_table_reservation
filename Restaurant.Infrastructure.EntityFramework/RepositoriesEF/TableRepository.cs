using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Infrastructure.EntityFramework.Data;

namespace Restaurant.Infrastructure.EntityFramework.RepositoriesEF;

public class TableRepository(ApplicationDbContext context)
    : EFRepository<Table, int>(context), ITableRepository
{
    private readonly DbSet<Table> _tables = context.Set<Table>();

    public async Task<IEnumerable<Table>> GetAvailableTablesAsync(CancellationToken cancellationToken)
        => await _tables
            .AsNoTracking()
            .Where(table => table.IsAvailable)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Table>> GetTablesBySeatsAsync(int minSeats, CancellationToken cancellationToken)
        => await _tables
            .AsNoTracking()
            .Where(table => table.Seats >= minSeats)
            .ToListAsync(cancellationToken);
}
