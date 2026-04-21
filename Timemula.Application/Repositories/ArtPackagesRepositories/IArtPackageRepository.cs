using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.ArtPackagesRepositories;

public interface IArtPackageRepository
{
    Task<LessonPackage> Add(LessonPackageModel resource, CancellationToken cancellationToken);
    Task<LessonPackage> Update(LessonPackage resource, CancellationToken cancellationToken);
    Task<LessonPackage> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<LessonPackage>> List(long categoryId, long subCategoryId, long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<LessonPackage>> ListByLesson(long lessonId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<LessonPackage> GetDetail(long id, CancellationToken cancellationToken);
    Task<Paginate<LessonPackage>> ListAll(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<EarningPackageDto>> GetEarningPackage(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
}
