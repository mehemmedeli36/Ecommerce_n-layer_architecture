namespace Ecommerce.Application.Common.Results.Interfaces
{
    public interface IResult
    {
        bool Success { get; }
        string? Message { get; }
        int Status { get; }
    }
}
