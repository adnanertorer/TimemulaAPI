using System;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.ErrLogRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ErrLogRepositories;

public class ErrLogRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IErrLogRepository
{
    public async Task AddLog(string type, string errText, CancellationToken cancellationToken)
    {
        ErrLog errLog = new()
        {
            CreatedAt = DateTime.UtcNow,
            LogText = errText,
            LogType = type
        };
        await _context.ErrLogs.AddAsync(errLog, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
    }
}