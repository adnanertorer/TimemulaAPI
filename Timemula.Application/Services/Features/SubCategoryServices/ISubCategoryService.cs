using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SubCategoryServices;

public interface ISubCategoryService
{
    Task<BaseResponse<SubCategory>> Add(SubCategoryModel subCategory, CancellationToken cancellationToken);
    Task<BaseResponse<SubCategory>> Update(SubCategoryModel subCategory, CancellationToken cancellationToken);
    Task<BaseResponse<SubCategory>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<SubCategory>>> List(PageRequestWithCategoryIdRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<SubCategoryModel>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<List<SubCategoryModel>>> ListAll(CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(string name, long categoryId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}
