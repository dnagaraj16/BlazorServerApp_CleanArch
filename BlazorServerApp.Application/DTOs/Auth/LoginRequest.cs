using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Application.DTOs.Auth
{
    public record LoginRequest(string UserName, string Password);

    // Mutable model for form
   
}
