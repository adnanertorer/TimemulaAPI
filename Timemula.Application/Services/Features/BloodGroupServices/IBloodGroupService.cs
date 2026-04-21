using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.BloodGroupServices;

public interface IBloodGroupService
{
    Task<BaseResponse<BloodGroup>> Add(BloodGroupModel bloodGroup, CancellationToken cancellationToken);
    Task<BaseResponse<BloodGroup>> Update(BloodGroupModel bloodGroup, CancellationToken cancellationToken);
    Task<BaseResponse<BloodGroup>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<BloodGroup>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<BloodGroup>> GetDetail(long id, CancellationToken cancellationToken);
}
