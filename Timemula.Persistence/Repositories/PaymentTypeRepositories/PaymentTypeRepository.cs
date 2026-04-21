using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.PaymentTypeRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.PaymentTypeRepositories;

public class PaymentTypeRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IPaymentTypeRepository
{
    public async Task<PaymentType> Add(PaymentType paymentType, CancellationToken cancellationToken)
    {
        await _context.PaymentTypes.AddAsync(paymentType, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return paymentType;
    }

    public async Task<PaymentType> Update(PaymentType paymentType, CancellationToken cancellationToken)
    {
        _context.PaymentTypes.Update(paymentType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return paymentType;
    }

    public async Task<PaymentType> Remove(long id, CancellationToken cancellationToken)
    {
        var paymentType = await GetDetail(id, cancellationToken);
        _context.PaymentTypes.Remove(paymentType);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return paymentType;
    }

    public async Task<Paginate<PaymentType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.PaymentTypes
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<PaymentType> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.PaymentTypes.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}