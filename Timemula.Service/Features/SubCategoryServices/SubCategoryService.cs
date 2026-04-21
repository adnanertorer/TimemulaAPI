using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SubCategoryRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.SubCategoryServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SubCategoryServices;

public class SubCategoryService(
    ISubCategoryRepository repo,
    ILogger<SubCategoryService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISubCategoryService
{
    public Task<BaseResponse<SubCategory>> Add(SubCategoryModel subCategory, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new SubCategory
            {
                CategoryId = subCategory.CategoryId,
                SubCategoryName = subCategory.Name
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<SubCategoryModel>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var subCategory = await repo.GetDetail(id, cancellationToken);
            var model = new SubCategoryModel
            {
                CategoryId = subCategory.CategoryId,
                Category = new WebApi.Domain.Resources.CategoryModel
                {
                    CategoryName = subCategory.Category.CategoryName,
                    Id = subCategory.CategoryId
                },
                Name = subCategory.SubCategoryName,
                Id = subCategory.Id
            };
            return model;
        });

    public Task<BaseResponse<StatusResource>> IsExists(string name, long categoryId, CancellationToken cancellationToken)
        => Execute(async () => await repo.IsExist(name, categoryId, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken)
        => Execute(() => repo.IsExist(id, cancellationToken));

    public Task<BaseResponse<Paginate<SubCategory>>> List(PageRequestWithCategoryIdRequest request, CancellationToken cancellationToken)
        => Execute(() => repo.List(request.PageRequest, request.CategoryId, CompanyId, cancellationToken));

    public Task<BaseResponse<List<SubCategoryModel>>> ListAll(CancellationToken cancellationToken)
        => Execute<List<SubCategoryModel>>(async () =>
        {
            var list = await repo.ListAll(CompanyId, cancellationToken);
            var subCategorList = list.Select(i => new SubCategoryModel
            {
                CategoryId = i.CategoryId,
                Name = i.SubCategoryName,
                Category = new WebApi.Domain.Resources.CategoryModel
                {
                    CategoryName = i.Category.CategoryName,
                    Id = i.Category.Id
                },
                Id = i.Id
            }).ToList();
            return subCategorList;
        });

    public Task<BaseResponse<SubCategory>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<SubCategory>> Update(SubCategoryModel subCategory, CancellationToken cancellationToken)
        => Execute<SubCategory>(async () =>
        {
            var entity = await repo.GetById(subCategory.Id, cancellationToken);
            entity.CategoryId = subCategory.CategoryId;
            entity.SubCategoryName = subCategory.Name;
            await repo.Update(entity, cancellationToken);
            return entity;
        });
}
