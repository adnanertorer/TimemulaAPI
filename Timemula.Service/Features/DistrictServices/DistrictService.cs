using Timemula.Application.Repositories.DistrictRepositories;
using Timemula.Application.Services.Features.DistrictServices;
using Timemula.Domain.Entities;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.DistrictServices;

public class DistrictService(IDistrictRepository districtRepository) : IDistrictService
{
    public async Task<BaseResponse<IEnumerable<District>>> List(int cityId, CancellationToken cancellationToken)
    {
        return new BaseResponse<IEnumerable<District>>()
        {
            ClientMessage = Messages.Successful,
            DynamicClass = await districtRepository.List(cityId, cancellationToken),
            Message = Messages.Successful,
            Success = true
        };
    }
}
