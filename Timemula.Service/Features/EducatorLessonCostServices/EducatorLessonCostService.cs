using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.EducatorLessonCostRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.EducatorLessonCostServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.EducatorLessonCostServices;

public class EducatorLessonCostService(
    IEducatorLessonCostRepository educatorLessonCostRepository,
    ILogger<EducatorLessonCostService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IEducatorLessonCostService
{
    public Task<BaseResponse<EducatorCost>> Add(EducatorCostModel resource, CancellationToken cancellationToken)
        => Execute(async () => await educatorLessonCostRepository.Add(resource, cancellationToken));

    public Task<BaseResponse<Paginate<EducatorCostDto>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<EducatorCostDto>>> ListByFilter(PageRequestWithEducatorCostFilterRequest request, CancellationToken cancellationToken)
        => Execute(() =>
        {
            request.Filter.CompanyId = CompanyId;
            return educatorLessonCostRepository.ListByFilter(request.PageRequest, request.Filter, cancellationToken);
        });

    public Task<BaseResponse<EducatorLessonCost>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<EducatorLessonCost>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<EducatorLessonCost>> Update(EducatorLessonCost resource, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.Update(resource, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorCost>>> GetByEducator(long educatorId, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.GetByEducator(educatorId, cancellationToken));

    public Task<BaseResponse<IEnumerable<EducatorCostProgramDto>>> GetProgramByEducator(long educatorId, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.GetProgramByEducator(educatorId, cancellationToken));

    public Task<BaseResponse<Paginate<DoneLessonDto>>> GetDoneLessons(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.GetDoneLessons(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLesson>>> GetDoneLessonsByEducator(PageRequestWithEducatorIdRequest request, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.GetDoneLessonsByEducator(request.PageRequest, request.EducatorId, cancellationToken));

    public Task<BaseResponse<EducatorCost>> EducatorCostRemove(long id, CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.EducatorCostRemove(id, cancellationToken));

    public Task<BaseResponse<EarningEducatorResource>> EarningEducator(CancellationToken cancellationToken)
        => Execute(() => educatorLessonCostRepository.EarningEducator(CompanyId, cancellationToken));
}
