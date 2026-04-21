using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.SearchResourceRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.SearchResourceRepositories;

public class SearchResourceRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ISearchResourceRepository
{
    public async Task<SearchResource> Add(SearchResource searchResource, CancellationToken cancellationToken)
    {
        await _context.SearchResources.AddAsync(searchResource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return searchResource;
    }

    public async Task<SearchResource> Update(SearchResource searchResource, CancellationToken cancellationToken)
    {
        _context.SearchResources.Update(searchResource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return searchResource;
    }

    public async Task<SearchResource> Remove(long id, CancellationToken cancellationToken)
    {
        var searchResource = await GetDetail(id, cancellationToken);
        _context.SearchResources.Remove(searchResource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return searchResource;
    }

    public async Task<Paginate<SearchResource>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.SearchResources
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<SearchResource> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.SearchResources.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}