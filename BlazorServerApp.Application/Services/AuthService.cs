using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.DTOs.Auth;
namespace BlazorServerApp.Application.Services
{

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        // private readonly IPasswordHasher _hasher;

        public AuthService(IUserRepository users)//, IPasswordHasher hasher)
        {
            _users = users;
            //_hasher = hasher;
        }

        public async Task<LoginResult> ValidateCredentialsAsync(LoginRequest req, CancellationToken ct)
        {
            var user = await _users.GetByUserNameAsync(req.UserName, ct);
            if (user is null) return new(false, null, null, "Invalid username/password");

            //if (!_hasher.Verify(req.Password, user.PasswordHash))
            //  return new(false, null, null, "Invalid username/password");

            return new(true, user.DisplayName ?? user.UserName, user.Id, null);
        }

    }
}