using FluentValidation.Results;

namespace Timemula.Domain.Wrappers;

public class BaseResponse<T> where T : class
{
    public T? DynamicClass { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string ClientMessage { get; set; }
    public BaseResponse(T? dynamic = null)
    {
        this.Success = true;
        this.DynamicClass = dynamic;
        this.Message = "Successfull";
        this.ClientMessage = "Successfull";
    }
    public BaseResponse(string message)
    {
        if (!string.IsNullOrWhiteSpace(message) && message.Contains("FK_"))
        {
            this.ClientMessage = Messages.Messages.ForeignKeyError;
            this.DynamicClass = new ValidationFailure
            {
                PropertyName = "FK",
                ErrorMessage = Messages.Messages.ForeignKeyError
            } as T;
        }
        else
        {
            this.ClientMessage = Messages.Messages.ErrorMessage;
            this.DynamicClass = new ValidationFailure
            {
                PropertyName = "Error",
                ErrorMessage = Messages.Messages.ErrorMessage
            } as T;
        }
        Success = false;
    }
}
