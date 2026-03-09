using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Application.DTOs.Auth
{
    public record LoginResult(bool Success, string? DisplayName, int? UserId, string? Error);
}
