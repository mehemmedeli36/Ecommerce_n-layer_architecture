using Ecommerce.Application.Common.DTOs;
using Ecommerce.Application.Common.Results.Interfaces;
using MediatR;

namespace Ecommerce.Application.Products.Command
{
    public class UpdateProductCommand : IRequest<IDataResult<IdDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
