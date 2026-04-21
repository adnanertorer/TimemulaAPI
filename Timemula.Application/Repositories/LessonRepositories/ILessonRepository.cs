using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.LessonRepositories;

public interface ILessonRepository
{
    Task<Lesson> Add(Lesson resource, CancellationToken cancellationToken);
    Task<Lesson> Update(Lesson resource, CancellationToken cancellationToken);
    Task<Lesson> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<Lesson>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Paginate<Lesson>> ListByCategory(PageRequest pageRequest, long categoryId, long subCategoryId, long companyId, CancellationToken cancellationToken);
    Task<Lesson> GetDetail(long id, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(string name, long categoryId, long subCategoryId, long companyId, CancellationToken cancellationToken);
    Task<StatusResource> IsExist(long id, CancellationToken cancellationToken);
}
