using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.LessonRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.LessonServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.LessonServices;

public class LessonService(
    ILessonRepository repo,
    ILogger<LessonService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ILessonService
{
    public Task<BaseResponse<Lesson>> Add(Lesson resource, CancellationToken cancellationToken)
        => Execute(async () => await repo.Add(resource, cancellationToken));

    public Task<BaseResponse<Lesson>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<Lesson>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<Lesson>>> ListByCategory(PageRequestCategoryWithSubCategoryRequest request, CancellationToken cancellationToken)
        => Execute(() => repo.ListByCategory(request.PageRequest, request.CategoryId, request.SubCategoryId, CompanyId, cancellationToken));

    public Task<BaseResponse<Lesson>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Lesson>> Update(Lesson resource, CancellationToken cancellationToken)
        => Execute(() => repo.Update(resource, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(string name, long categoryId, long subCategoryId, CancellationToken cancellationToken)
        => Execute(() => repo.IsExist(name, categoryId, subCategoryId, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken)
        => Execute(() => repo.IsExist(id, cancellationToken));
}
