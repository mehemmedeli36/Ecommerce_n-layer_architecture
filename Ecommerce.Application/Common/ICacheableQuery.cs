using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Common
{
    public interface ICacheableQuery
    {
        string CacheKey { get; }
        int ExpirationMinutes { get; }
    }
}
