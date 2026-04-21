using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ArtPackagesRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ArtPackagesServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ArtPackagesServices;

public class ArtPackagesService(
    IArtPackageRepository artPackageRepository,
    ICurrentUser currentUser,
    ILogger<ArtPackagesService> logger)
        : BaseService(logger, currentUser), IArtPackagesService
{
    public Task<BaseResponse<LessonPackage>> Add(LessonPackageModel resource, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.Add(resource, cancellationToken));

    public Task<BaseResponse<LessonPackage>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<LessonPackage>>> List(GetArtPackageListRequest getArtPackageListRequest, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.List(getArtPackageListRequest.CategoryId, getArtPackageListRequest.SubCategoryId, CompanyId, getArtPackageListRequest.PageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<LessonPackage>>> ListAll(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.ListAll(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<EarningPackageDto>>> GetEarningPackage(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.GetEarningPackage(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<LessonPackage>>> ListByLesson(ListByLessonRequest listByLessonRequest, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.ListByLesson(listByLessonRequest.LessonId, listByLessonRequest.PageRequest, cancellationToken));

    public Task<BaseResponse<LessonPackage>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => artPackageRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<LessonPackage>> Update(ArtPackageResource resource, CancellationToken cancellationToken)
    {
        return Execute(async () =>
            {
                var entity = await artPackageRepository.GetDetail(resource.Id, cancellationToken);
                entity.Duration = resource.Duration;
                entity.IsActive = resource.IsActive ?? entity.IsActive;
                entity.LessonPackageName = resource.ArtPackageName;
                entity.CategoryId = resource.CategoryId;
                entity.CreatedAt = DateTime.UtcNow;
                entity.LessonId = resource.LessonId;
                entity.Discount = resource.Discount ?? entity.Discount;
                entity.MaxCapacity = resource.MaxCapacity;
                entity.ParticipantId = resource.ParticipantId;
                entity.ParticipantTypeId = resource.ParticipantTypeId;
                entity.SeanceCount = resource.SeanceCount;
                entity.SeancePrice = resource.SeancePrice;
                entity.SubCategoryId = resource.SubCategoryId;
                entity.UnitPrice = resource.UnitPrice;
                entity.Description = resource.Description ?? entity.Description;
                return await artPackageRepository.Update(entity, cancellationToken);
            }
        );
    }
}
