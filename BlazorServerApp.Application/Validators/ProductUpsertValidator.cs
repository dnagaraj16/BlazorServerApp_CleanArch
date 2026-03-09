using BlazorServerApp.Application.DTOs.Products;
using FluentValidation;

namespace BlazorServerApp.Application.Validators
{

    public class ProductUpsertValidator : AbstractValidator<ProductUpsertRequest>
    {
        public ProductUpsertValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        }
    }

}
