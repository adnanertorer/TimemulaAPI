using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.CityRepositories;

public interface ICityRepository
{
    Task<IEnumerable<City>> List(CancellationToken cancellationToken);
}
