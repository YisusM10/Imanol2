using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminNoticias.Services;
using AdminNoticias.Models;
using AdminNoticias.ViewModels;

namespace AdminNoticias.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, IAuthService authService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _authService = authService;
            _logger = logger;
        }

        
        public async Task<IActionResult> Index()
        {
            var usuarios = await _userService.GetAllAsync();
            var viewModel = usuarios.Select(u => new UserIndexViewModel
            {
                Id = u.Id,
                Username = u.Username,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                LastLoginAt = u.LastLoginAt,
                NewsCount = u.News?.Count ?? 0
            }).ToList();

            return View(viewModel);
        }

      
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _userService.GetByIdAsync(id.Value);
            if (usuario == null) return NotFound();

            var viewModel = new UserDetailsViewModel
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                FirstName = usuario.FirstName,
                LastName = usuario.LastName,
                FullName = usuario.FullName,
                Role = usuario.Role,
                IsActive = usuario.IsActive,
                CreatedAt = usuario.CreatedAt,
                UpdatedAt = usuario.UpdatedAt,
                LastLoginAt = usuario.LastLoginAt,
                News = usuario.News?.Select(n => new UserNewsViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    IsPublished = n.IsPublished,
                    CreatedAt = n.CreatedAt
                }).ToList() ?? new List<UserNewsViewModel>()
            };

            return View(viewModel);
        }

      
        public IActionResult Create()
        {
            return View(new CreateUserViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    
                    if (await _userService.UsernameExistsAsync(model.Username))
                    {
                        ModelState.AddModelError("Username", "El nombre de usuario ya existe.");
                        return View(model);
                    }

                    if (await _userService.EmailExistsAsync(model.Email))
                    {
                        ModelState.AddModelError("Email", "El email ya está registrado.");
                        return View(model);
                    }

                    
                    var user = await _userService.CreateAsync(model);

                    TempData["Success"] = "Usuario creado exitosamente.";
                    _logger.LogInformation("Usuario creado: {Username}", model.Username);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al crear usuario: {Message}", ex.Message);
                    ModelState.AddModelError(string.Empty, $"Error al crear el usuario: {ex.Message}");
                }
            }

            
            return View(model);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _userService.GetByIdAsync(id.Value);
            if (usuario == null) return NotFound();

            var viewModel = new EditUserViewModel
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                FirstName = usuario.FirstName,
                LastName = usuario.LastName,
                Role = usuario.Role,
                IsActive = usuario.IsActive,
                CreatedAt = usuario.CreatedAt,
                LastLoginAt = usuario.LastLoginAt,
                NewsCount = usuario.News?.Count ?? 0
            };

            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditUserViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    
                    if (await _userService.UsernameExistsAsync(model.Username, id))
                    {
                        ModelState.AddModelError("Username", "El nombre de usuario ya existe.");
                        return View(model);
                    }

                    if (await _userService.EmailExistsAsync(model.Email, id))
                    {
                        ModelState.AddModelError("Email", "El email ya está registrado.");
                        return View(model);
                    }

                   
                    var usuario = await _userService.GetByIdAsync(id);
                    if (usuario == null) return NotFound();

                    usuario.Username = model.Username;
                    usuario.Email = model.Email;
                    usuario.FirstName = model.FirstName;
                    usuario.LastName = model.LastName;
                    usuario.Role = model.Role;
                    usuario.IsActive = model.IsActive;
                    usuario.UpdatedAt = DateTime.Now;

                    var result = await _userService.UpdateAsync(usuario);
                    if (result == null)
                    {
                        return NotFound();
                    }

                    TempData["Success"] = "Usuario actualizado exitosamente.";
                    _logger.LogInformation("Usuario actualizado: {Username}", model.Username);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar usuario {Id}", id);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el usuario.");
                }
            }
            return View(model);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _userService.GetByIdAsync(id.Value);
            if (usuario == null) return NotFound();

            var viewModel = new DeleteUserViewModel
            {
                Id = usuario.Id,
                Username = usuario.Username,
                FullName = usuario.FullName,
                Email = usuario.Email,
                Role = usuario.Role,
                IsActive = usuario.IsActive,
                CreatedAt = usuario.CreatedAt,
                LastLoginAt = usuario.LastLoginAt,
                NewsCount = usuario.News?.Count ?? 0,
                CanDelete = usuario.News?.Count == 0,
                News = usuario.News?.Select(n => new UserNewsViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    IsPublished = n.IsPublished,
                    CreatedAt = n.CreatedAt
                }).ToList() ?? new List<UserNewsViewModel>()
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _userService.DeleteAsync(id);
                if (!result)
                {
                    TempData["Error"] = "No se puede eliminar el usuario porque tiene noticias asociadas.";
                }
                else
                {
                    TempData["Success"] = "Usuario eliminado exitosamente.";
                    _logger.LogInformation("Usuario eliminado: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario {Id}", id);
                TempData["Error"] = "Ocurrió un error al eliminar el usuario.";
            }

            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> ChangePassword(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _userService.GetByIdAsync(id.Value);
            if (usuario == null) return NotFound();

            var model = new ChangePasswordViewModel { UserId = id.Value };
            ViewBag.UserName = usuario.FullName;
            return View(model);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _authService.ChangePasswordAsync(model.UserId, model.NewPassword);
                    if (result)
                    {
                        TempData["Success"] = "Contraseña cambiada exitosamente.";
                        _logger.LogInformation("Contraseña cambiada para usuario {UserId}", model.UserId);
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "No se pudo cambiar la contraseña.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al cambiar contraseña para usuario {UserId}", model.UserId);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al cambiar la contraseña.");
                }
            }

            var usuario = await _userService.GetByIdAsync(model.UserId);
            ViewBag.UserName = usuario?.FullName;
            return View(model);
        }
    }
}