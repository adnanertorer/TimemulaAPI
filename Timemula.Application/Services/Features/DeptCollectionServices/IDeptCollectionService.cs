using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.DeptCollectionServices;

public interface IDeptCollectionService
{
    Task<BaseResponse<DeptCollection>> Add(DeptCollectionModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DeptCollection>> Update(DeptCollectionModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DeptCollection>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<DeptCollectionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<DeptCollectionModel>>> GetByFilter(PageRequestWithDeptCollectionFilterRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<DeptCollection>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentDeptCollectionResource>> AddInstallmentDetail(InstallmentDeptCollectionResource resource, CancellationToken cancellationToken);
}
