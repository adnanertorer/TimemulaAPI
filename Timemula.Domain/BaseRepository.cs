namespace Timemula.Domain;

public class BaseRepository
{
    protected readonly TimemulaDbContext _context;
    protected readonly IUnitOfWork _unitOfWork;

    public BaseRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }
}
