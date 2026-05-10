using AutoMapper;
using Ecommerce.Application.Common;
using Ecommerce.Application.Common.DTOs;
using Ecommerce.Application.Common.Results.Concretes;
using Ecommerce.Application.Common.Results.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;
using MediatR;

namespace Ecommerce.Application.Products.Command
{
    public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, IDataResult<IdDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CreateProductCommandHandler(IApplicationDbContext context, IProductRepository productRepository, IMapper mapper)
        {
            _context = context;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IDataResult<IdDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
               Product product= _mapper.Map<Product>(request);
               await _productRepository.AddAsync(product);
               return new SuccessDataResult<IdDto>(data: new IdDto(product.Id));
            }
            catch (Exception e)
            {
                return new ErrorDataResult<IdDto>(message: e.Message);
            }
        }
    }
}
