using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CustomerLessonTempServices;

public interface ICustomerLessonTempService
{
    Task<BaseResponse<CustomerLessonsTemp>> Add(CustomerLessonsTempModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerDay>> AddCustomerDay(CustomerDay resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerLessonsTemp>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerLessonsTemp>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CustomerLessonsTemp>>> AddRange(List<CustomerLessonsTempModel> resource, CancellationToken cancellationToken);
}
