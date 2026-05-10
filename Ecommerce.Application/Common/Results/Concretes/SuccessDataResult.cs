namespace Ecommerce.Application.Common.Results.Concretes
{
    public record SuccessDataResult<T>:DataResult<T>
    {
        public SuccessDataResult(T data, int? status=200, string? message=default):base(true,status ?? 200,message,data)
        {
        }
    }
}
