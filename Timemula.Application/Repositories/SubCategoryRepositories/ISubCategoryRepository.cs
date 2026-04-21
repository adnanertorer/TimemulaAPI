using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.SubCategoryRepositories;

public interface ISubCategoryRepository
{
    Task<SubCategory> Add(SubCategory subCategory, CancellationToken cancellationToken);
    Task<SubCategory> Update(SubCategory subCategory, CancellationToken cancellationToken);
    Task<SubCategory> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<SubCategory>> List(PageRequest pageRequest, long categoryId, long companyId, CancellationToken cancellationToken);
    Task<IEnumerable<SubCategory>> ListAll(long companyId, CancellationToken cancellationToken);
    Task<SubCategory> GetDetail(long id, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(string name, long categoryId, long companyId, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(long id, CancellationToken cancellationToken);
    Task<SubCategory> GetById(long id, CancellationToken cancellationToken);
}
