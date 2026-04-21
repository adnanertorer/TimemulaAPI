using Microsoft.Extensions.Logging;
using Timemula.Domain.Wrappers;

namespace Timemula.Domain.Abstracts;

public abstract class BaseService(ILogger logger, ICurrentUser currentUser)
{
    protected readonly ILogger _logger = logger;
    protected readonly ICurrentUser _currentUser = currentUser;

    protected long UserId => _currentUser.GetUserId()!.Value;
    protected long CompanyId => _currentUser.CompanyId()!.Value;

    protected async Task<BaseResponse<T>> Execute<T>(Func<Task<T>> func) where T : class
    {
        try
        {
            var data = await func();

            if (data == null)
                return new BaseResponse<T>
                {
                    ClientMessage = Messages.Messages.DataNotFound,
                    DynamicClass = null,
                    Message = Messages.Messages.DataNotFound,
                    Success = false,
                };

            return new BaseResponse<T>
            {
                Success = true,
                Message = Messages.Messages.Successful,
                ClientMessage = Messages.Messages.Successful,
                DynamicClass = data
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            return new BaseResponse<T>
            {
                Success = false,
                Message = ex.Message,
                ClientMessage = Messages.Messages.ErrorMessage,
                DynamicClass = null
            };
        }
    }
}