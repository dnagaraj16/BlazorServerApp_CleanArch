using BlazorServerApp.Application.DTOs.Auth;

namespace BlazorServerApp.Application.Abstractions.Auth
{

    public interface IAuthService
    {
        Task<LoginResult> ValidateCredentialsAsync(LoginRequest req, CancellationToken ct);
    }

}
