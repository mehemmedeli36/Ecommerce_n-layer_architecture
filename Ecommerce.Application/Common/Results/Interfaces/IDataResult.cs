namespace Ecommerce.Application.Common.Results.Interfaces
{
    public interface IDataResult<T> :IResult
    {
        public T? Data { get; }
    }
}
