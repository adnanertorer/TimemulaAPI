using System.Threading;
using System.Threading.Tasks;
using Timemula.Domain;

namespace Timemula.Persistence;

public class UnitOfWork(TimemulaDbContext dbContext) : IUnitOfWork
{
    private readonly TimemulaDbContext _dbContext = dbContext;

    public async Task ComplateAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public void Complate()
    {
        _dbContext.SaveChanges();
    }

}
