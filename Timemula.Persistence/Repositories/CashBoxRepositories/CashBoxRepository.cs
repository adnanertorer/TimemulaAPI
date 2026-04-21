using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CashBoxRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.CashBoxRepositories;

public class CashBoxRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), ICashBoxRepository
{
    public async Task<CashBox> Add(CashBoxModel resource, CancellationToken cancellationToken)
    {
        var entity = new CashBox
        {
            BankAccountNumber = resource.BankAccountNumber,
            CashBoxName = resource.CashBoxName,
            CashBoxType = resource.CashBoxType,
            Iban = resource.Iban,
            CreatedAt = resource.CreatedAt,
            CreatedBy = resource.CreatedBy
        };

        await _context.CashBoxes.AddAsync(entity, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return entity;
    }

    public async Task<CashBox> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CashBoxes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CashBox>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.CashBoxes
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<CashBox> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.CashBoxes.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CashBox> Update(CashBox resource, CancellationToken cancellationToken)
    {
        _context.CashBoxes.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
    
    
}
