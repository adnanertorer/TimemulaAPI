using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ParticipantTypeRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ParticipantTypeRepositories;

public class ParticipantTypeRepo(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IParticipantType
{
    public async Task<ParticipantType> Add(ParticipantType resource, CancellationToken cancellationToken)
    {
        await _context.ParticipantTypes.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<ParticipantType> GetById(long id, CancellationToken cancellationToken)
    {
        return await _context.ParticipantTypes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<ParticipantType>> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.ParticipantTypes
            .AsNoTracking()
            .OrderBy(i => i.ParticipantTypeName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<ParticipantType> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetById(id, cancellationToken);
        _context.ParticipantTypes.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<ParticipantType> Update(ParticipantType resource, CancellationToken cancellationToken)
    {
        _context.ParticipantTypes.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
