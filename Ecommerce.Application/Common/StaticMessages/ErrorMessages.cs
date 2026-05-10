using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Common.StaticMessages
{
    public class ErrorMessages
    {
        public ErrorMessages()
        {
           string culture= CultureInfo.CurrentCulture.Name;
            this.InvalidId = StaticMessage.GetInvalidId(culture);
        }
        public string? InvalidId { get; }
    }
}
