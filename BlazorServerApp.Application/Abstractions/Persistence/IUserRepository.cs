using BlazorServerApp.Domain.Entities;

namespace BlazorServerApp.Application.Abstractions.Persistence
{

    public interface IUserRepository
    {
        Task<UserProfile?> GetByUserNameAsync(string userName, CancellationToken ct);
        Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken ct);
    }

}
