using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;


namespace Timemula.Application.Repositories.SupplierRepositories;

public interface ISupplierRepository
{
    Task<Supplier> Add(Supplier resource, CancellationToken cancellationToken);
    Task<Supplier> Update(Supplier resource, CancellationToken cancellationToken);
    Task<Supplier> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<Supplier>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Supplier> GetDetail(long id, CancellationToken cancellationToken);
}
