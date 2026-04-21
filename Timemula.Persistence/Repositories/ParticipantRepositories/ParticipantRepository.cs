using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ParticipantRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ParticipantRepositories;

public class ParticipantRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IParticipantRepository
{
    public async Task<Participant> Add(Participant resource, CancellationToken cancellationToken)
    {
        await _context.Participants.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Participant> GetById(long id, CancellationToken cancellationToken)
    {
        return await _context.Participants.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<Participant>> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.Participants
            .AsNoTracking()
            .OrderBy(i => i.ParticipantName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Participant> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetById(id, cancellationToken);
        _context.Participants.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Participant> Update(Participant resource, CancellationToken cancellationToken)
    {
        _context.Participants.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
