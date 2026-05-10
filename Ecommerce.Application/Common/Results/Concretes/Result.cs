using Ecommerce.Application.Common.Results.Interfaces;
namespace Ecommerce.Application.Common.Results.Concretes
{
    public record Result:IResult
    {
        protected Result(bool success, int status, string? message)
        {
            Success = success;
            Status = status;
            Message = message;
        }
        public bool Success { get; }
        public string? Message { get; }
        public int Status { get; }
    }
}
