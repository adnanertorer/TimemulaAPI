using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SupplierServices;

public interface ISupplierService
{
    Task<BaseResponse<Supplier>> Add(SupplierModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Supplier>> Update(SupplierModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Supplier>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Supplier>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Supplier>> GetDetail(long id, CancellationToken cancellationToken);
}
