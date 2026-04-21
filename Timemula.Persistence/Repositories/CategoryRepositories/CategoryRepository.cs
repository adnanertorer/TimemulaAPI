using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CategoryRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.CategoryRepositories;

public class CategoryRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICategoryRepository
{
    public async Task<Category> Add(Category category, CancellationToken cancellationToken)
    {
        await _context.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return category;
    }

    public async Task<Category> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Categories.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<StatusResource> IsExist(string name, long companyId, CancellationToken cancellationToken)
    {
        var isExist = await _context.Categories
            .AsNoTracking()
            .AnyAsync(i => i.CategoryName == name
            && i.CompanyId == companyId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExist(long categoryId, CancellationToken cancellationToken)
    {
        var isExist = await _context.Categories
        .AsNoTracking()
             .AnyAsync(i => i.Id == categoryId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<IEnumerable<Category>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.CategoryName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.Categories.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Category> Update(Category category, CancellationToken cancellationToken)
    {
        _context.Categories.Update(category);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return category;
    }
}
