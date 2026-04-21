using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.EducatorDaysHoursRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.EducatorDaysHoursRepositories;

public class EducatorDaysHoursRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IEducatorDaysHoursRepository
{
    public async Task<EducatorDaysHour> Add(EducatorDaysHour resource, CancellationToken cancellationToken)
    {
        await _context.EducatorDaysHours.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<IEnumerable<EducatorDaysHour>> GetByEducator(long educatorId, CancellationToken cancellationToken)
    {
        return await _context.EducatorDaysHours
            .AsNoTracking()
            .Where(i => i.EducatorId == educatorId)
            .ToListAsync(cancellationToken);
    }

    public async Task<EducatorDaysHour> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.EducatorDaysHours.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<EducatorDaysHour>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.EducatorDaysHours
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.EducatorId)
            .ToListAsync(cancellationToken);
    }

    public async Task<EducatorDaysHour> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.EducatorDaysHours.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<EducatorDaysHour> Update(EducatorDaysHour resource, CancellationToken cancellationToken)
    {
        _context.EducatorDaysHours.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<StatusResource> IsExist(long educatorId, TimeSpan startTime, TimeSpan finishTime, int day, long companyId, CancellationToken cancellationToken)
    {
        var isExist = await _context.EducatorDaysHours
            .AsNoTracking()
            .AnyAsync(i => i.EducatorId == educatorId
            && i.StartTime == startTime
            && i.FinishTime == finishTime
            && i.Day == day
            && i.CompanyId == companyId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExist(long id, CancellationToken cancellationToken)
    {
        var isExist = await _context.EducatorDaysHours
        .AsNoTracking()
             .AnyAsync(i => i.Id == id, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }
}
