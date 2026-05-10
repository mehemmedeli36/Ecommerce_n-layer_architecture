using Ecommerce.Application.Common;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace Ecommerce.Application.Products.Cash
{
    public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICacheableQuery
    {
        private readonly IMemoryCache _cache;

        public CachingBehavior(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var cacheKey = request.CacheKey;
            if (_cache.TryGetValue(cacheKey, out TResponse? response))
            {
                return response!;
            }

            response = await next();
            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(request.ExpirationMinutes));
            return response;
        }
    }
}
