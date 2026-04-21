using Microsoft.EntityFrameworkCore;
using Timemula.Domain;
using Timemula.Domain.Abstracts;

namespace Timemula.Application.BussinesConcrete;

public class EducatorAvailabilityService(TimemulaDbContext context) : IEducatorAvailabilityService
{
    private readonly TimemulaDbContext _context = context;


    /// <summary>
    /// Egitmen verilen gun ve saat araliginda musait mi?.
    /// </summary>
    public async Task<bool> IsEducatorAvailable(long educatorId, int day, TimeSpan start, TimeSpan finish, CancellationToken cancellationToken = default)
    {
        // mesai saatlerini al
        var workingHours = await _context.EducatorDaysHours
        .AsNoTracking()
        .Where(e => e.EducatorId == educatorId && e.Day == day)
        .ToListAsync(cancellationToken: cancellationToken);


        if (workingHours == null || workingHours.Count == 0)
            return false; // egitmen belirtilen saatte calismiyor


        // egitmen verilen saat araliginda calisiyor mu kontrol et
        return workingHours.Any(w => w.StartTime <= start && w.FinishTime >= finish);
    }
}
