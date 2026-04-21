using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SubCategoryRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.SubCategoryRepositories;

public class SubCategoryRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ISubCategoryRepository
{
    public async Task<SubCategory> Add(SubCategory subCategory, CancellationToken cancellationToken)
    {
        await _context.SubCategories.AddAsync(subCategory, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subCategory;
    }

    public async Task<SubCategory> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.SubCategories
            .AsNoTracking()
            .Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<SubCategory> GetById(long id, CancellationToken cancellationToken)
    {
        return await _context.SubCategories.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<StatusResource> IsExist(string name, long categoryId, long companyId, CancellationToken cancellationToken)
    {
        var isExist = await _context.SubCategories
            .AsNoTracking()
            .AnyAsync(i => i.SubCategoryName == name && i.CategoryId == categoryId
            && i.CompanyId == companyId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExist(long id, CancellationToken cancellationToken)
    {
        var isExist = await _context.SubCategories
        .AsNoTracking()
             .AnyAsync(i => i.Id == id, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<Paginate<SubCategory>> List(PageRequest pageRequest, long categoryId, long companyId, CancellationToken cancellationToken)
    {
        return await _context.SubCategories
            .AsNoTracking()
            .Where(i=>i.CategoryId == categoryId && i.CompanyId == companyId)
            .OrderBy(i => i.SubCategoryName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<IEnumerable<SubCategory>> ListAll(long companyId, CancellationToken cancellationToken)
    {
        return await _context.SubCategories
            .Include(i=>i.Category)
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.SubCategoryName)
            .ToListAsync(cancellationToken);
    }

    public async Task<SubCategory> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.SubCategories.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<SubCategory> Update(SubCategory subCategory, CancellationToken cancellationToken)
    {
        _context.SubCategories.Update(subCategory);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subCategory;
    }
}
