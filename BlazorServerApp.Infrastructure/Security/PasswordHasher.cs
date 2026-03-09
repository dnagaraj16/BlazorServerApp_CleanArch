using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Infrastructure.Security
{

    public interface IPasswordHasher
    {
        bool Verify(string providedPassword, string storedHash);
    }

    public sealed class PasswordHasher : IPasswordHasher
    {
        // Replace with your org-approved hashing (PBKDF2/BCrypt/Argon2).
        // If DB stores plain password today, compare directly (not recommended).
        public bool Verify(string providedPassword, string storedHash)
            => storedHash == providedPassword; // TEMP only
    }

}
