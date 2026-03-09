using BlazorServerApp.Application.DTOs.Auth;
using FluentValidation;

namespace BlazorServerApp.Application.Validators
{

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().MinimumLength(3);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(4);
        }
    }

    //public class LoginModelValidator : AbstractValidator<LoginModel>
    //{
    //    public LoginModelValidator()
    //    {
    //        RuleFor(x => x.UserName).NotEmpty().MinimumLength(3);
    //        RuleFor(x => x.Password).NotEmpty().MinimumLength(4);
    //    }
    //}

}
