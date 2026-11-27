using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Infrastructure.EntityFramework.Data;

namespace Restaurant.Infrastructure.EntityFramework.RepositoriesEF;

public class ClientRepository(ApplicationDbContext context)
    : EFRepository<Client, Guid>(context), IClientRepository
{
    private readonly DbSet<Client> _clients = context.Set<Client>();

    public async Task<Client?> GetByPhoneAsync(string phone, CancellationToken cancellationToken)
    {
        // Phone — value object с конвертером в строку, поэтому сравниваем после материализации
        var clients = await _clients.AsNoTracking().ToListAsync(cancellationToken);
        return clients.FirstOrDefault(client => client.Phone.Value == phone);
    }
}
