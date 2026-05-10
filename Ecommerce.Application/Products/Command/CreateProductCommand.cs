using Ecommerce.Application.Common.DTOs;
using Ecommerce.Application.Common.Results.Interfaces;
using MediatR;

namespace Ecommerce.Application.Products.Command
{
        public record CreateProductCommand(string Name,decimal Price,string Description) : IRequest<IDataResult<IdDto>>
        {
        }
}