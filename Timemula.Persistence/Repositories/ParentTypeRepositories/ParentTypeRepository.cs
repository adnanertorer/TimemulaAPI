using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ParentTypeRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ParentTypeRepositories;

public class ParentTypeRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IParentTypeRepository
{
    public async Task<ParentType> Add(ParentType parentType, CancellationToken cancellationToken)
    {
        await _context.ParentTypes.AddAsync(parentType, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return parentType;
    }

    public async Task<ParentType> Update(ParentType parentType, CancellationToken cancellationToken)
    {
        _context.ParentTypes.Update(parentType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return parentType;
    }

    public async Task<ParentType> Remove(long id, CancellationToken cancellationToken)
    {
        var parentType = await GetDetail(id, cancellationToken);
        _context.ParentTypes.Remove(parentType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return parentType;
    }

    public async Task<Paginate<ParentType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.ParentTypes
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<ParentType> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.ParentTypes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}