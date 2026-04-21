using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.DiseaseMainRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.DiseaseMainRepositories;

public class DiseaseMainRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IDiseaseMainRepository
{
    public async Task<DiseaseMain> Add(DiseaseMain resource, CancellationToken cancellationToken)
    {
        await _context.DiseaseMains.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<DiseaseSub> AddSub(DiseaseSub resource, CancellationToken cancellationToken)
    {
        await _context.DiseaseSubs.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<DiseaseMain> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.DiseaseMains.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<DiseaseSub> GetDetailSub(long id, CancellationToken cancellationToken)
    {
        return await _context.DiseaseSubs.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<DiseaseMain>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.DiseaseMains
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.DiseaseCategoryName)
            .ToListAsync(cancellationToken);
    }

    public async Task<DiseaseMain> Remove(long id, CancellationToken cancellationToken)
    {
        var model = await GetDetail(id, cancellationToken);
        _context.DiseaseMains.Remove(model);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<DiseaseSub> RemoveSub(long id, CancellationToken cancellationToken)
    {
        var model = await GetDetailSub(id, cancellationToken);
        _context.DiseaseSubs.Remove(model);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<IEnumerable<DiseaseSub>> SubList(long mainId, CancellationToken cancellationToken)
    {
        return await _context.DiseaseSubs
            .AsNoTracking()
            .Where(i => i.DiseaseMainId == mainId)
            .OrderBy(i => i.DiseaseName)
            .ToListAsync(cancellationToken);
    }

    public async Task<DiseaseMain> Update(DiseaseMain resource, CancellationToken cancellationToken)
    {
        _context.DiseaseMains.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<DiseaseSub> UpdateSub(DiseaseSub resource, CancellationToken cancellationToken)
    {
        _context.DiseaseSubs.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
