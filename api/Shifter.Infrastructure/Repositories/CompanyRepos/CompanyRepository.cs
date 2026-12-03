using Microsoft.EntityFrameworkCore;
using Shifter.Application.Interfaces.Repositories.CompanyRepos;
using Shifter.Core.Entities.Tenant;
using Shifter.Infrastructure.Data;

namespace Shifter.Infrastructure.Repositories.CompanyRepos;

public class CompanyRepository(ShifterDbContext dbContext) : ICompanyRepository
{
    private readonly ShifterDbContext _dbContext = dbContext;

    /// <inheritdoc/>
    public void Add(Company company)
    {
        if (company == null) throw new ArgumentNullException(nameof(company), "Company cannot be null.");
        if (string.IsNullOrEmpty(company.Abn)) throw new ArgumentOutOfRangeException(nameof(company.Abn), "ABN must be provided");
        if (company.Name == null) throw new ArgumentNullException(nameof(company.Name), "Company name must be provided");

        _dbContext.Companies.Add(company);
    }
   
    /// <inheritdoc/>
    public async Task<bool> ExistsByAbnAsync(string abn)
    {
        return await _dbContext.Companies.AnyAsync(c => c.Abn == abn);
    }
}
