using Ecommerce.Application.Common.StaticMessages;
using Ecommerce.Application.Products.Query;
using FluentValidation;

namespace Ecommerce.Application.Products.Validation
{
    public class GetProductByIdQueryValidator : AbstractValidator<GetProductByIdQuery>
    {
        public GetProductByIdQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage(new ErrorMessages().InvalidId).NotEmpty().WithMessage(new ErrorMessages().InvalidId);
        }
    }
}
