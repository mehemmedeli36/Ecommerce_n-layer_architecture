namespace Ecommerce.Application.Common.Results.Concretes
{
    public record ErrorResult:Result
    {
        public ErrorResult(int? status = 400, string? message = default) : base(false, status ?? 400, message)
        {

        }
    }
}
