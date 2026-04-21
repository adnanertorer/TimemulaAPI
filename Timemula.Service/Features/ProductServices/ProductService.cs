using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ProductRepositories;
using Timemula.Application.Services.Features.ProductServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ProductServices;

public class ProductService(
    IProductRepository repo,
    ILogger<ProductService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IProductService
{
    public Task<BaseResponse<Product>> Add(ProductModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new Product
            {
                Name = resource.Name,
                Description = resource.Description,
                IsActive = resource.IsActive,
                Price = resource.Price,
                ProductPhoto = null,
                IsDeleted = false
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<Product>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetById(id, cancellationToken));

    public Task<BaseResponse<Paginate<Product>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Product>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Product>> Update(ProductModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetById(resource.Id, cancellationToken);
            entity.Description = resource.Description;
            entity.IsActive = resource.IsActive;
            entity.Price = resource.Price;
            entity.Name = resource.Name;

            return await repo.Update(entity, cancellationToken);
        }
);
}
