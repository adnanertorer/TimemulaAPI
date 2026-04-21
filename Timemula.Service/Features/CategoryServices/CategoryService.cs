using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CategoryRepositories;
using Timemula.Application.Services.Features.CategoryServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Service.Features.CategoryServices;

public class CategoryService(
    ICategoryRepository repository,
    ICurrentUser currentUser,
    ILogger<CategoryService> logger) : BaseService(logger, currentUser), ICategoryService
{
    public Task<BaseResponse<Category>> Add(CategoryModel category, CancellationToken cancellationToken)
    {
        Category entity = new()
        {
            CategoryName = category.CategoryName,
            IsDeleted = false
        };

        return Execute(() => repository.Add(entity, cancellationToken));
    }

    public Task<BaseResponse<Category>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(string name, CancellationToken cancellationToken)
        => Execute(() => repository.IsExist(name, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long categoryId, CancellationToken cancellationToken)
        => Execute(() => repository.IsExist(categoryId, cancellationToken));

    public Task<BaseResponse<IEnumerable<Category>>> List(CancellationToken cancellationToken)
        => Execute(() => repository.List(CompanyId, cancellationToken));

    public Task<BaseResponse<Category>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public Task<BaseResponse<Category>> Update(CategoryModel category, CancellationToken cancellationToken)
        => Execute(() => {
            Category entity = new()
            {
                CategoryName = category.CategoryName,
                Id = category.Id,
                CreatedBy = UserId
            };
            return repository.Update(entity, cancellationToken); });
}
