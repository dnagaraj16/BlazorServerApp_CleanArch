using BlazorServerApp.Web.models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BlazorServerApp.Web.Pages
{
    [AllowAnonymous]
    public class SecureLoginModel : PageModel
    {
        [BindProperty]
        public SecureLoginInputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string ReturnUrl { get; set; }
        public void OnGet()
        {
            ReturnUrl ??= "/";

            //ReturnUrl = string.IsNullOrWhiteSpace(returnURL)
            //            ? Url.Content("~/")
            //            : returnURL;

        }

        public async Task<IActionResult> OnPostAsync()
        {

            //returnURL = returnURL ?? Url.Content("~/");
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Validate credentials (this is just a placeholder, replace with your actual validation logic)
            if (Input.UserName == "admin" && Input.Password == "password")
            {
                // Create claims and sign in the user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Input.UserName)
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = false, // Set to true if you want the cookie to persist across sessions
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15) // Set the expiration time for the cookie
                };


                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity), authProperties);


                if (!Url.IsLocalUrl(ReturnUrl))
                    ReturnUrl = "/";


                return LocalRedirect(ReturnUrl);
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }


      

    }
}
