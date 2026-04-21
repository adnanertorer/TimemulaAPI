using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.EducatorLessonCostServices;

public interface IEducatorLessonCostService
{
    Task<BaseResponse<EducatorCost>> Add(EducatorCostModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<EducatorLessonCost>> Update(EducatorLessonCost resource, CancellationToken cancellationToken);
    Task<BaseResponse<EducatorLessonCost>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<EducatorCostDto>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<EducatorCostDto>>> ListByFilter(PageRequestWithEducatorCostFilterRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<EducatorLessonCost>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorCost>>> GetByEducator(long educatorId, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<EducatorCostProgramDto>>> GetProgramByEducator(long educatorId, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<DoneLessonDto>>> GetDoneLessons(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLesson>>> GetDoneLessonsByEducator(PageRequestWithEducatorIdRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<EarningEducatorResource>> EarningEducator(CancellationToken cancellationToken);
    Task<BaseResponse<EducatorCost>> EducatorCostRemove(long id, CancellationToken cancellationToken);
}
