using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SV22T1020143.DataLayers.Interfaces;
using SV22T1020143.Models.Security;
using BCrypt.Net;

namespace SV22T1020143.Shop.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IUserAccountRepository _userAccountRepository;

        public RegisterModel(IUserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
        }

        [BindProperty]
        public string UserName { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "All fields are required.";
                return Page();
            }

            if (await _userAccountRepository.GetUserByUserNameAsync(UserName) != null)
            {
                ErrorMessage = "Username already exists.";
                return Page();
            }

            if (await _userAccountRepository.GetUserByEmailAsync(Email) != null)
            {
                ErrorMessage = "Email already exists.";
                return Page();
            }

            var user = new UserAccount
            {
                UserName = UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password),
                Email = Email,
                CreatedDate = DateTime.UtcNow
            };

            await _userAccountRepository.RegisterAsync(user);
            return RedirectToPage("/Account/Login");
        }
    }
}