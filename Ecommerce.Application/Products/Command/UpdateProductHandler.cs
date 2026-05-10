using Ecommerce.Application.Common.DTOs;
using Ecommerce.Application.Common.Results.Concretes;
using Ecommerce.Application.Common.Results.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using MediatR;

namespace Ecommerce.Application.Products.Command
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, IDataResult<IdDto>>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IDataResult<IdDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var product = new Product
                {
                    Id = request.Id,
                    Name = request.Name,
                    Price = request.Price,
                    CreatedAt = DateTime.UtcNow,
                    Description = "test1",
                    IsDeleted = false,
                };
                await _productRepository.UpdateAsync(product);
                return new SuccessDataResult<IdDto>(data: new IdDto(product.Id));
            }
            catch (Exception e)
            {
                return new ErrorDataResult<IdDto>(message:e.Message);
            }
        }
    }
}
