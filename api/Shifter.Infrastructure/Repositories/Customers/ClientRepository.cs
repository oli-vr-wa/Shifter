using Microsoft.EntityFrameworkCore;
using Shifter.Application.Interfaces.Repositories.Customers;
using Shifter.Core.Entities.Customers;
using Shifter.Infrastructure.Data;

namespace Shifter.Infrastructure.Repositories.Customers;

public class ClientRepository(ShifterDbContext dbContext) : IClientRepository
{
    private readonly ShifterDbContext _dbContext = dbContext;

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(Guid clientId, CancellationToken ct) => await _dbContext.Clients.AnyAsync(c => c.Id == clientId, ct);

    /// <inheritdoc />
    public void Add(Client client) => _dbContext.Clients.Add(client);
    

    /// <inheritdoc />
    public async Task<IEnumerable<Client>> GetAllAsync(CancellationToken ct = default) => await _dbContext.Clients.ToListAsync(ct);    

    /// <inheritdoc />
    public async Task<Client?> GetByIdAsync(Guid clientId, CancellationToken ct = default) =>    
        await _dbContext.Clients
            .Include(c => c.Address)
            .Include(c => c.Contacts)
            .FirstOrDefaultAsync(c => c.Id == clientId, ct);
    

    /// <inheritdoc />
    public IQueryable<Client> GetQueryable() => _dbContext.Clients.AsQueryable();
    
}
