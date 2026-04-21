using Timemula.Domain.Entities;
using Timemula.Application.Dtos;

namespace Timemula.Application.Repositories.CategoryRepositories
{
    public interface ICategoryRepository
    {
        Task<Category> Add(Category category, CancellationToken cancellationToken);
        Task<Category> Update(Category category, CancellationToken cancellationToken);
        Task<Category> Remove(long id, CancellationToken cancellationToken);
        Task<IEnumerable<Category>> List(long companyId, CancellationToken cancellationToken);
        Task<Category> GetDetail(long id, CancellationToken cancellationToken);
        Task<StatusResource> IsExist(string name, long companyId, CancellationToken cancellationToken);
        Task<StatusResource> IsExist(long categoryId, CancellationToken cancellationToken);
    }
}
