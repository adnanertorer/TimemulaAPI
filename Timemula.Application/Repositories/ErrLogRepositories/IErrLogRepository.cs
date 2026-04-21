using System.Threading.Tasks;

namespace Timemula.Application.Repositories.ErrLogRepositories
{
    public interface IErrLogRepository
    {
        Task AddLog(string type, string errText, CancellationToken cancellationToken);
    }
}