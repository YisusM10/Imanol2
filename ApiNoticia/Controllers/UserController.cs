using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNoticia.Models;
using ApiNoticia.DTOs;

namespace ApiNoticia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: api/user
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userManager.Users.ToList();

            var userDtos = users.Select(u => new UserDto
            {
                Id = int.Parse(u.Id), // Ojo: si usas GUID, puedes cambiar a string
                Username = u.UserName ?? "",
                Email = u.Email ?? "",
                FirstName = "", // Si quieres, puedes agregar propiedades extendidas en Identity
                LastName = "",
                Role = _userManager.GetRolesAsync(u).Result.FirstOrDefault() ?? "Editor",
                IsActive = true, // Podrías usar LockoutEnabled/LockoutEnd para esto
                CreatedAt = DateTime.Now, // No está en Identity por defecto
                UpdatedAt = DateTime.Now,
                LastLoginAt = null
            }).ToList();

            return Ok(userDtos);
        }

        // POST: api/user
        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                return BadRequest($"Role {dto.Role} does not exist.");
            }

            var user = new IdentityUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                EmailConfirmed = true // opcional
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, dto.Role);

            return Ok(new { Message = "User created successfully." });
        }

        // PUT: api/user/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.UserName = dto.Username;
            user.Email = dto.Email;

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.FirstOrDefault() != dto.Role)
            {
                if (!await _roleManager.RoleExistsAsync(dto.Role))
                    return BadRequest($"Role {dto.Role} does not exist.");

                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, dto.Role);
            }

            // IsActive se puede manejar con Lockout
            if (!dto.IsActive)
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            else
                await _userManager.SetLockoutEndDateAsync(user, null);

            return NoContent();
        }

        // DELETE: api/user/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.DeleteAsync(user);
            return NoContent();
        }
    }
}
