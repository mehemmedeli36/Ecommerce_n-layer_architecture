using System.Text.Json.Serialization;

namespace Ecommerce.Application.Common.Results.Concretes
{
    public record ErrorDataResult<T>:DataResult<T>
    {
        public ErrorDataResult(T data, int? status, string? message) : base(false, status ?? 400, message, data)
        {
        }
        public ErrorDataResult(T? data, string message, object? errors, int? status) : base(false, status ?? 400, message,data)
        {
            Errors = errors;
        }
        public ErrorDataResult(object errors, int? status) : base(false, status ?? 400, default,default)
        {
            Errors = errors;
        }

        public ErrorDataResult(string message, int? status=400) : base(false, status ?? 400, message, default)
        {
        }


        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Errors { get; set; }
    }
}
