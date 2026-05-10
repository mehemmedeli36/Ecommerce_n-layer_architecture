using Ecommerce.Application.Common.Results.Interfaces;
using System.Text.Json.Serialization;

namespace Ecommerce.Application.Common.Results.Concretes
{
    public  record DataResult<T>: Result, IDataResult<T>
    {
        protected DataResult(bool success,int status, string? message, T? data):base(success,status,message)
        {
            Data = data;
        }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get;}
    }
}
