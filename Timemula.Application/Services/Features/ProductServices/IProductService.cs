using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ProductServices;

public interface IProductService
{
    Task<BaseResponse<Product>> Add(ProductModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Product>> Update(ProductModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Product>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Product>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Product>> GetDetail(long id, CancellationToken cancellationToken);
}
