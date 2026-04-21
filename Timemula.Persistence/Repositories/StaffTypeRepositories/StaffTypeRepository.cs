using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.StaffTypeRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.StaffTypeRepositories;

public class StaffTypeRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), IStaffTypeRepository
{
    public async Task<StaffType> Add(StaffType staffType, CancellationToken cancellationToken)
    {
        await _context.StaffTypes.AddAsync(staffType, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return staffType;
    }

    public async Task<StaffType> Update(StaffType staffType, CancellationToken cancellationToken)
    {
        _context.StaffTypes.Update(staffType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return staffType;
    }

    public async Task<StaffType> Remove(long id, CancellationToken cancellationToken)
    {
        var staffType = await GetDetail(id, cancellationToken);
        _context.StaffTypes.Remove(staffType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return staffType;
    }

    public async Task<IEnumerable<StaffType>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.StaffTypes
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<StaffType> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.StaffTypes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}