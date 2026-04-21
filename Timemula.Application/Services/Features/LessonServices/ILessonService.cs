using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.LessonServices;

public interface ILessonService
{
    Task<BaseResponse<Lesson>> Add(Lesson resource, CancellationToken cancellationToken);
    Task<BaseResponse<Lesson>> Update(Lesson resource, CancellationToken cancellationToken);
    Task<BaseResponse<Lesson>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Lesson>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Lesson>>> ListByCategory(PageRequestCategoryWithSubCategoryRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<Lesson>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(string name, long categoryId, long subCategoryId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}
