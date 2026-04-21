namespace Timemula.Domain.Abstracts;

public interface ICurrentUser
{
    public long? GetUserId();
    public long? CompanyId();
}

