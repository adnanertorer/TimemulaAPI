using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.DeptCollectionRepositories
{
    public interface IDeptCollectionRepository
    {
        Task<DeptCollection> Add(DeptCollection resourc, CancellationToken cancellationToken);
        Task<DeptCollection> Update(DeptCollection resource, CancellationToken cancellationToken);
        Task<DeptCollection> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<DeptCollectionModel>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<Paginate<DeptCollectionModel>> GetByFilter(PageRequest pageRequest, DeptCollectionFilter filter, CancellationToken cancellationToken);
        Task<DeptCollection> GetDetail(long id, CancellationToken cancellationToken);
        Task<InstallmentDeptCollectionResource> AddInstallmentDetail(InstallmentDeptCollectionResource resource, CancellationToken cancellationToken);
    }
}
