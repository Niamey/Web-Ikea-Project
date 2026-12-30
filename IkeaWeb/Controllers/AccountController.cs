using IkeaWeb.Models;
using IkeaWeb.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IkeaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var email = model.Email.Trim();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                DateOfBirth = model.DateOfBirth,
                Country = model.Country?.Trim(),
                Address = model.Address?.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return BadRequest(ModelState);
            }

            await _userManager.AddToRoleAsync(user, AppRoles.Customer);

            await _signInManager.SignInAsync(user, isPersistent: false);

            return Ok(new
            {
                message = "Реєстрація успішна.",
                email = user.Email,
                role = AppRoles.Customer
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { message = "Вихід виконано." });
        }

        [Authorize]
        [HttpGet("personal-data")]
        public async Task<IActionResult> GetPersonalData()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var roles = await _userManager.GetRolesAsync(user);

            var model = new PersonalDataViewModel
            {
                //Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                Country = user.Country,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber
            };

            return Ok(new
            {
                personalData = model,
                roles
            });
        }

        [Authorize]
        [HttpPut("personal-data")]
        public async Task<IActionResult> UpdatePersonalData([FromBody] PersonalDataViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.DateOfBirth = model.DateOfBirth;
            user.Country = model.Country?.Trim();
            user.Address = model.Address?.Trim();
            user.PhoneNumber = model.PhoneNumber?.Trim();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return BadRequest(ModelState);
            }

            return Ok(new
            {
                message = "Особисті дані оновлено.",
                personalData = model
            });
        }

        private void AddErrors(IdentityResult result)
        {
            var errors = result.Errors.Where(e =>
                e.Code != nameof(IdentityErrorDescriber.DuplicateUserName));

            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }

}
