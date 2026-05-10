using AutoMapper;
using Ecommerce.Application.Common.Results.Concretes;
using Ecommerce.Application.Common.Results.Interfaces;
using Ecommerce.Application.Products.DTOs;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using MediatR;

namespace Ecommerce.Application.Products.Query
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, IDataResult<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public GetProductByIdHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IDataResult<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Product product = await _productRepository.GetByIdAsync(request.Id);
                if(product == null) return new ErrorDataResult<ProductDto>(message: "not found",404);
                ProductDto productDto= _mapper.Map<ProductDto>(product);
                return new SuccessDataResult<ProductDto>(data:productDto,200);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<ProductDto>(message: e.Message);
            }
        }
    }
}
