using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.DistrictRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.DistrictRepositories;

public class DistrictRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork)
    , IDistrictRepository
{
    public async Task<IEnumerable<District>> List(int cityId, CancellationToken cancellationToken)
    {
        return await _context.Districts.
            AsNoTracking().
            Where(d => d.CityId == cityId)
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);
    }
}
