using Ecommerce.Application.Common.Results.Interfaces;

namespace Ecommerce.Application.Common.Results.Concretes
{
    public record SuccessResult:Result
    {
        public SuccessResult(int? status=200, string? message=default):base(true,status ?? 200,message){}
    }
}
