using Timemula.Application.Repositories.CityRepositories;
using Timemula.Application.Services.Features.CityServices;
using Timemula.Domain.Entities;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CityServices;

public class CityService(ICityRepository cityRepository) : ICityService
{
    public async Task<BaseResponse<IEnumerable<City>>> List(CancellationToken cancellationToken)
    {
        return new BaseResponse<IEnumerable<City>>()
        {
            ClientMessage = Messages.Successful,
            DynamicClass = await cityRepository.List(cancellationToken),
            Message = Messages.Successful,
            Success = true
        };
    }
}
