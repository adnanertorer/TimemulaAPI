using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SalaryTypeServices;

public interface ISalaryTypeService
{
    Task<BaseResponse<SalaryType>> Add(SalaryTypeModel salaryType, CancellationToken cancellationToken);
    Task<BaseResponse<SalaryType>> Update(SalaryTypeModel salaryType, CancellationToken cancellationToken);
    Task<BaseResponse<SalaryType>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<SalaryType>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<SalaryType>> GetDetail(long id, CancellationToken cancellationToken);
}
