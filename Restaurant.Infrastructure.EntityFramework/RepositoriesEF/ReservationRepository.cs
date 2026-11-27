using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Infrastructure.EntityFramework.Data;

namespace Restaurant.Infrastructure.EntityFramework.RepositoriesEF;

public class ReservationRepository(ApplicationDbContext context)
    : EFRepository<Reservation, Guid>(context), IReservationRepository
{
    private readonly DbSet<Reservation> _reservations = context.Set<Reservation>();

    private IQueryable<Reservation> WithDetails()
        => _reservations
            .Include(reservation => reservation.Client)
            .Include(reservation => reservation.Table);

    public override async Task<IReadOnlyList<Reservation>> GetAllAsync(
        CancellationToken cancellationToken,
        bool asNoTracking = false)
        => await (asNoTracking ? WithDetails().AsNoTracking() : WithDetails())
            .ToListAsync(cancellationToken);

    public override async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await WithDetails().FirstOrDefaultAsync(reservation => reservation.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetByClientIdAsync(
        Guid clientId,
        CancellationToken cancellationToken)
        => await WithDetails()
            .AsNoTracking()
            .Where(reservation => reservation.Client.Id == clientId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetByDateAsync(
        DateTime date,
        CancellationToken cancellationToken)
    {
        var dateStart = date.Date;
        var dateEnd = dateStart.AddDays(1);

        return await WithDetails()
            .AsNoTracking()
            .Where(reservation => reservation.StartTime < dateEnd && reservation.EndTime > dateStart)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByStatusAsync(
        ReservationStatus status,
        CancellationToken cancellationToken)
        => await WithDetails()
            .AsNoTracking()
            .Where(reservation => reservation.Status == status)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetNoShowCandidatesAsync(
        DateTime now,
        CancellationToken cancellationToken)
    {
        var noShowThreshold = now.AddMinutes(-Reservation.NoShowGracePeriod.TotalMinutes);

        return await _reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status == ReservationStatus.Confirmed
                                  && reservation.StartTime <= noShowThreshold)
            .ToListAsync(cancellationToken);
    }
}
