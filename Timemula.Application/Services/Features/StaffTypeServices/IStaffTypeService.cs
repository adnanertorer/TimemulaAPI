using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.StaffTypeServices;

public interface IStaffTypeService
{
    Task<BaseResponse<StaffType>> Add(StaffTypeModel staffType, CancellationToken cancellationToken);
    Task<BaseResponse<StaffType>> Update(StaffTypeModel staffType, CancellationToken cancellationToken);
    Task<BaseResponse<StaffType>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<StaffType>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<StaffType>> GetDetail(long id, CancellationToken cancellationToken);
}
