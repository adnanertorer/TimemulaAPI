using System.Collections.Generic;
using System.Threading.Tasks;
using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.LessonEducatorRepositories
{
    public interface ILessonEducatorRepository
    {
        Task<LessonEducator> Add(LessonEducator resource, CancellationToken cancellationToken);
        Task<LessonEducator> Update(LessonEducator resource, CancellationToken cancellationToken);
        Task<LessonEducator> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<LessonEducator>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<LessonEducator> GetDetail(long id, CancellationToken cancellationToken);
        Task<Paginate<LessonEducator>> ListGetByLesson(PageRequest pageRequest, long lessonId, CancellationToken cancellationToken);
        Task<IEnumerable<EducatorLessonCurrentResource>> GetEducatorLessons(long educatorId, long companyId, CancellationToken cancellationToken);
        Task<IEnumerable<EducatorLessonSessionModel>> GetEducatorPackageSessions(string unicStrId, long companyId, CancellationToken cancellationToken);
        Task<StatusResource> IsExists(long lessonId, long educatorId, long companyId, CancellationToken cancellationToken);
        Task<StatusResource> IsExists(long id, CancellationToken cancellationToken);
    }
}
