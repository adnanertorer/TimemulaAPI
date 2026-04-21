using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.SalaryTypeRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.SalaryTypeRepositories;

public class SalaryTypeRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ISalaryTypeRepository
{
    public async Task<SalaryType> Add(SalaryType salaryType, CancellationToken cancellationToken)
    {
        await _context.SalaryTypes.AddAsync(salaryType, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return salaryType;
    }

    public async Task<SalaryType> Update(SalaryType salaryType, CancellationToken cancellationToken)
    {
        _context.SalaryTypes.Update(salaryType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return salaryType;
    }

    public async Task<SalaryType> Remove(long id, CancellationToken cancellationToken)
    {
        var salaryType = await GetDetail(id, cancellationToken);
        _context.SalaryTypes.Remove(salaryType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return salaryType;
    }

    public async Task<Paginate<SalaryType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.SalaryTypes
            .AsNoTracking()
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<SalaryType> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.SalaryTypes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}