using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Timemula.Application.Repositories.BloodGroupRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.BloodGroupRepositories;

public class BloodGroupRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), IBloodGroupRepository
{
    public async Task<BloodGroup> Add(BloodGroup bloodGroup, CancellationToken cancellationToken)
    {
        await _context.BloodGroups.AddAsync(bloodGroup, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return bloodGroup;
    }

    public async Task<BloodGroup> Update(BloodGroup bloodGroup, CancellationToken cancellationToken)
    {
        _context.BloodGroups.Update(bloodGroup);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return bloodGroup;
    }

    public async Task<BloodGroup> Remove(long id, CancellationToken cancellationToken)
    {
        var bloodGroup = await GetDetail(id, cancellationToken);
        _context.BloodGroups.Remove(bloodGroup);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return bloodGroup;
    }

    public async Task<IEnumerable<BloodGroup>> List(CancellationToken cancellationToken)
    {
        return await _context.BloodGroups.ToListAsync(cancellationToken);
    }

    public async Task<BloodGroup> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.BloodGroups.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}