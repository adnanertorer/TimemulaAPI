using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ArtServiceRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ArtServiceRepositories;

public class ArtServiceRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), IArtServiceRepository
{
    public async Task<MainService> Add(MainService artService, CancellationToken cancellationToken)
    {
        await _context.ArtServices.AddAsync(artService, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return artService;
    }

    public async Task<MainService> Update(MainService artService, CancellationToken cancellationToken)
    {
        _context.ArtServices.Update(artService);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return artService;
    }

    public async Task<MainService> Remove(long id, CancellationToken cancellationToken)
    {
        var artService = await GetDetail(id, cancellationToken);
        _context.ArtServices.Remove(artService);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return artService;
    }

    public async Task<Paginate<MainService>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.ArtServices
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<MainService> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.ArtServices.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}