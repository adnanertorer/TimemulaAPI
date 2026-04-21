using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.LessonEducatorServices;

public interface ILessonEducatorService
{
    Task<BaseResponse<LessonEducator>> Add(LessonEducatorModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<LessonEducator>> Update(LessonEducatorModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<LessonEducator>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<LessonEducator>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<LessonEducator>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<LessonEducator>>> ListGetByLesson(PageRequestWithLessonIdRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorLessonCurrentResource>>> GetEducatorLessons(long educatorId, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorLessonSessionModel>>> GetEducatorPackageSessions(string unicStrId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long lessonId, long educatorId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}
