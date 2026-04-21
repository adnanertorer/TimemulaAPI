using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.ProductRepositories
{
    public interface IProductRepository
    {
        Task<Product> Add(Product resource, CancellationToken cancellationToken);
        Task<Product> Update(Product resource, CancellationToken cancellationToken);
        Task<Product> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<Product>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<Product> GetById(long id, CancellationToken cancellationToken);
    }
}
