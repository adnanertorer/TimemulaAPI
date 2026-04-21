using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.SubServiceRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.SubServiceRepositories;

public class SubServiceRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ISubServiceRepository
{
    public async Task<SubService> Add(SubService subService, CancellationToken cancellationToken)
    {
        await _context.SubServices.AddAsync(subService, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subService;
    }

    public async Task<SubService> Update(SubService subService, CancellationToken cancellationToken)
    {
        _context.SubServices.Update(subService);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subService;
    }

    public async Task<SubService> Remove(long id, CancellationToken cancellationToken)
    {
        var subService = await GetDetail(id, cancellationToken);
        _context.SubServices.Remove(subService);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subService;
    }

    public async Task<Paginate<SubService>> List(PageRequest pageRequest, long id, long companyId, CancellationToken cancellationToken)
    {
        return await _context.SubServices
            .AsNoTracking()
            .Where(i=>i.MainServiceId == id && i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<SubService> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.SubServices.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}