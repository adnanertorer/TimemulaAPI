using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CityServices;

public interface ICityService
{
    Task<BaseResponse<IEnumerable<City>>> List(CancellationToken cancellationToken);
}
