using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Application.Services.Features.CategoryServices;

public interface ICategoryService
{
    Task<BaseResponse<Category>> Add(CategoryModel category, CancellationToken cancellationToken);
    Task<BaseResponse<Category>> Update(CategoryModel category, CancellationToken cancellationToken);
    Task<BaseResponse<Category>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<Category>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<Category>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(string name, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long categoryId, CancellationToken cancellationToken);
}
