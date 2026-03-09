using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Domain.Entities
{

    public class UserProfile
    {
        public int Id { get; set; }
        public string UserName { get; set; } = default!;
        public string PasswordHash { get; set; } = default!; // strongly recommended
        public bool IsActive { get; set; }

        // optional (if you have them)
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
    }

}
