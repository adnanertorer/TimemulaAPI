using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.CityRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.CityRepositories;

public class CityRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICityRepository
{
    public async Task<IEnumerable<City>> List(CancellationToken cancellationToken)
    {
        return await _context.Cities.AsNoTracking().ToListAsync(cancellationToken);
    }
}
