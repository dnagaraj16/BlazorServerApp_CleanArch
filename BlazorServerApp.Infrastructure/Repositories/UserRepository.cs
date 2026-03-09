using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Domain.Entities;
using BlazorServerApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlazorServerApp.Infrastructure.Repositories
{

    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public Task<UserProfile?> GetByUserNameAsync(string userName, CancellationToken ct)
            => _db.UserProfiles.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive, ct);

        public async Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken ct)
        {
            // Prefer SP: e.g., EXEC dbo.sp_UserRoles_GetByUserId @UserId
            // If you already have a roles table/SP, plug it here.
            // Returning dummy placeholder list is NOT done; implement with your SP.

            // Example pattern if you map roles to a keyless type:
            // var roles = await _db.Set<RoleRow>().FromSqlInterpolated($"EXEC dbo.sp_UserRoles_GetByUserId @UserId={userId}")
            //   .AsNoTracking().Select(r => r.RoleName).ToListAsync(ct);

            return Array.Empty<string>();
        }
    }

}
