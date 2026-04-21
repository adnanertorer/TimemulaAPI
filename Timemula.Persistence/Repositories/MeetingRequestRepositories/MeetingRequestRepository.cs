using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.MeetingRequestRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.MeetingRequestRepositories;

public class MeetingRequestRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IMeetingRequestRepository
{
    public async Task<MeetingRequest> Add(MeetingRequest resource, CancellationToken cancellationToken)
    {
        await _context.MeetingRequests.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<MeetingRequest> GetById(long id, CancellationToken cancellationToken)
    {
        return await _context.MeetingRequests.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<MeetingRequest>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.MeetingRequests
            .Include(i=>i.Staff)
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.MeetingDate)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<MeetingRequest> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetById(id, cancellationToken);
        _context.MeetingRequests.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<MeetingRequest> Update(MeetingRequest resource, CancellationToken cancellationToken)
    {
        _context.MeetingRequests.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<MeetingRequest> SetDone(long id, CancellationToken cancellationToken)
    {
        var resource = await GetById(id, cancellationToken);
        resource.IsDone = true;
        return await Update(resource, cancellationToken);
    }
    
    public async Task<Paginate<MeetingRequest>> MeetingInWeek(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;
        var todayUtc = utcNow.Date; // UTC'de bugünün başlangıcı
        var thisWeekStart = todayUtc.AddDays(-(int)todayUtc.DayOfWeek);
        var thisWeekEnd = thisWeekStart.AddDays(7).AddSeconds(-1);
        
        return await _context.MeetingRequests
            .Include(i=>i.Staff)
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .Where(i => i.MeetingDate >= thisWeekStart)
            .Where(i => i.MeetingDate <= thisWeekEnd)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }
}
