using System.Security.Claims;
using Application.Account.DTOs;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ShelterProjectsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult> registerUser(RegisterDto registerDto)
        {
            if (registerDto.Role != "Shelter" && registerDto.Role != "Adopter")
            {
                return BadRequest("User role must be either 'Shelter' or 'Adopter'.");
            }

            if (String.IsNullOrWhiteSpace(registerDto.DisplayName))
            {
                return BadRequest("DisplayName is required.");
            }

            var user = new AppUser
            {
                DisplayName = registerDto.DisplayName.Trim(),
                Email = registerDto.Email.Trim(),
                UserName = registerDto.Email.Trim(),
                City = registerDto.City?.Trim()
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return ValidationProblem();
            }

            await userManager.AddToRoleAsync(user, registerDto.Role);

            return Ok();
        }

        [Authorize]
        [HttpGet("user-info")]
        public async Task<ActionResult<UserDto>> getUserInfo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            { 
                return Unauthorized();
            }
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized();
            }

            var roles = await userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                DisplayName = user.DisplayName ?? user.Email!,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "Adopter",
                City = user.City
            };
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return NoContent();
        }
    }
}
