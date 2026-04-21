using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.SubServiceClassroomRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.SubServiceClassroomRepositories;

public class SubServiceClassroomRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ISubServiceClassroomRepository
{
    public async Task<SubServiceClassroom> Add(SubServiceClassroom subServiceClassroom, CancellationToken cancellationToken)
    {
        await _context.SubServiceClassrooms.AddAsync(subServiceClassroom, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subServiceClassroom;
    }

    public async Task<SubServiceClassroom> Update(SubServiceClassroom subServiceClassroom, CancellationToken cancellationToken)
    {
        _context.SubServiceClassrooms.Update(subServiceClassroom);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subServiceClassroom;
    }

    public async Task<SubServiceClassroom> Remove(long id, CancellationToken cancellationToken)
    {
        var subServiceClassroom = await GetDetail(id, cancellationToken);
        _context.SubServiceClassrooms.Remove(subServiceClassroom);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return subServiceClassroom;
    }

    public async Task<Paginate<SubServiceClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.SubServiceClassrooms
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<SubServiceClassroom> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.SubServiceClassrooms.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}