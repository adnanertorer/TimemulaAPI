using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.DistrictServices;

public interface IDistrictService
{
    Task<BaseResponse<IEnumerable<District>>> List(int cityId, CancellationToken cancellationToken);
}
