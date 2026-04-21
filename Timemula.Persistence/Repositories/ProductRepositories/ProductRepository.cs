using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ProductRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ProductRepositories;

public class ProductRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IProductRepository
{
    public async Task<Product> Add(Product resource, CancellationToken cancellationToken)
    {
        await _context.Products.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Product> GetById(long id, CancellationToken cancellationToken)
    {
        return await _context.Products.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<Product>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.Name)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Product> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetById(id, cancellationToken);
        _context.Products.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Product> Update(Product resource, CancellationToken cancellationToken)
    {
        _context.Products.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
