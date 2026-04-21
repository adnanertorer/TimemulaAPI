using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ParentTypeServices;

public interface IParentTypeService
{
    Task<BaseResponse<ParentType>> Add(ParentTypeModel parentType, CancellationToken cancellationToken);
    Task<BaseResponse<ParentType>> Update(ParentTypeModel parentType, CancellationToken cancellationToken);
    Task<BaseResponse<ParentType>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ParentType>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<ParentType>> GetDetail(long id, CancellationToken cancellationToken);
}