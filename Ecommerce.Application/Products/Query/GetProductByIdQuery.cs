using Ecommerce.Application.Common.Results.Interfaces;
using Ecommerce.Application.Products.DTOs;
using MediatR;

namespace Ecommerce.Application.Products.Query
{
    public sealed record GetProductByIdQuery(int Id):IRequest<IDataResult<ProductDto>>
    {
    }
}
