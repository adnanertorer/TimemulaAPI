using Timemula.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Timemula.Application.Repositories.DistrictRepositories;

public interface IDistrictRepository
{
    Task<IEnumerable<District>> List(int cityId, CancellationToken cancellationToken);
}
