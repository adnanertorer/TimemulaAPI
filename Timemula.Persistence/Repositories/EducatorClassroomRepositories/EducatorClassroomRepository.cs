using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.EducatorClassroomRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.EducatorClassroomRepositories;

public class EducatorClassroomRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IEducatorClassroomRepository
{
    public async Task<EducatorClassroom> Add(EducatorClassroom resource, CancellationToken cancellationToken)
    {   
        await _context.EducatorClassrooms.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<EducatorClassroom> GetDetail(int id, CancellationToken cancellationToken)
    {
        return await _context.EducatorClassrooms.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<EducatorClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.EducatorClassrooms.AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .OrderBy(i => i.Id).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<EducatorClassroom> Remove(int id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.EducatorClassrooms.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<EducatorClassroom> Update(EducatorClassroom resource, CancellationToken cancellationToken)
    {
        _context.EducatorClassrooms.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}
