using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CustomerLessonTempRepositories;
using Timemula.Application.Services.Features.CustomerLessonTempServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CustomerLessonTempServices;

public class CustomerLessonTempService(
    ICustomerLessonTempRepository repo,
    ILogger<CustomerLessonTempService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ICustomerLessonTempService
{
    public Task<BaseResponse<CustomerLessonsTemp>> Add(CustomerLessonsTempModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new CustomerLessonsTemp
            {
                LessonPackageId = resource.ArtPackageId,
                ClassroomId = resource.ClassroomId,
                EducatorId = resource.EducatorId,
                StartDate = resource.StartDate,
                FinishDate = resource.FinishDate,
                IsDone = resource.IsDone,
                UnicStrId = resource.UnicStrId,
                LessonId = resource.LessonId,
                IsPayedToEducator = resource.IsPayedToEducator,
                UnicKey = resource.UnicKey,
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<CustomerDay>> AddCustomerDay(CustomerDay resource, CancellationToken cancellationToken)
        => Execute(() => repo.AddCustomerDay(resource, cancellationToken));

    public Task<BaseResponse<CustomerLessonsTemp>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<CustomerLessonsTemp>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<CustomerLessonsTemp>>> AddRange(List<CustomerLessonsTempModel> resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entities = new List<CustomerLessonsTemp>();
            foreach (var item in resource)
            {
                var entity = new CustomerLessonsTemp
                {
                    LessonPackageId = item.ArtPackageId,
                    ClassroomId = item.ClassroomId,
                    EducatorId = item.EducatorId,
                    StartDate = item.StartDate,
                    FinishDate = item.FinishDate,
                    IsDone = item.IsDone,
                    UnicStrId = item.UnicStrId,
                    LessonId = item.LessonId,
                    IsPayedToEducator = item.IsPayedToEducator,
                    UnicKey = item.UnicKey
                };
                entities.Add(entity);
            }

            return await repo.AddRange(entities, cancellationToken);
        });

    public Task<BaseResponse<CustomerLessonsTemp>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));
}
