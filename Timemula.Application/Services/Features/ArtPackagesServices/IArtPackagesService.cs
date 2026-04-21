using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ArtPackagesServices;

public interface IArtPackagesService
{
    Task<BaseResponse<LessonPackage>> Add(LessonPackageModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<LessonPackage>> Update(ArtPackageResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<LessonPackage>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<LessonPackage>>> List(GetArtPackageListRequest getArtPackageListRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<LessonPackage>>> ListByLesson(ListByLessonRequest listByLessonRequest, CancellationToken cancellationToken);
    Task<BaseResponse<LessonPackage>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<LessonPackage>>> ListAll(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<EarningPackageDto>>> GetEarningPackage(PageRequest pageRequest, CancellationToken cancellationToken);
}
