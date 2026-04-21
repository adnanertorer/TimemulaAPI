using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.CustomerHealthRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.CustomerHealthRepositories;

public class CustomerHealthRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICustomerHealthRepository
{
    public async Task<CustomerHealth> Add(CustomerHealth resource, CancellationToken cancellationToken)
    {
        await _context.CustomerHealths.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CustomerHealth> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CustomerHealths.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CustomerHealth>> List(long customerId, CancellationToken cancellationToken)
    {
        return await _context.CustomerHealths
            .Include(i=>i.DiseaseMain)
            .Include(i=>i.DiseaseSub)
            .AsNoTracking()
            .Where(i=>i.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerHealth> Remove(long id, CancellationToken cancellationToken)
    {
        var model = await GetDetail(id, cancellationToken);
        _context.CustomerHealths.Remove(model);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<CustomerHealth> Update(CustomerHealth resource, CancellationToken cancellationToken)
    {
        _context.CustomerHealths.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
