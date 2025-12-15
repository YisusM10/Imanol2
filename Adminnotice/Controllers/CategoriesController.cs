using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminNoticias.Services;
using AdminNoticias.Models;
using AdminNoticias.ViewModels;

namespace AdminNoticias.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategoryService categoryService, ILogger<CategoriesController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();

            var viewModel = new CategoryIndexViewModel
            {
                Categories = categories.Select(c => new CategoryListItemViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    NewsCount = c.News?.Count ?? 0
                }).ToList(),
                TotalCategories = categories.Count(),
                ActiveCategories = categories.Count(c => c.IsActive),
                InactiveCategories = categories.Count(c => !c.IsActive)
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            var viewModel = new CategoryDetailsViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                NewsCount = category.News?.Count ?? 0,
                RecentNews = category.News?.Take(5).Select(n => new CategoryNewsItemViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    PublishedAt = n.PublishedAt ?? DateTime.MinValue,
                    IsPublished = n.IsPublished
                }).ToList() ?? new List<CategoryNewsItemViewModel>()
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new CategoryCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateViewModel viewModel)
        {
            _logger.LogInformation("Iniciando proceso de creación de categoría. Nombre: {Name}", viewModel?.Name ?? "NULL");

            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState no es válido. Errores:");
                foreach (var modelError in ModelState)
                {
                    foreach (var error in modelError.Value.Errors)
                    {
                        _logger.LogWarning("Campo: {Field}, Error: {Error}", modelError.Key, error.ErrorMessage);
                    }
                }

                TempData["ModelStateErrors"] = string.Join("; ",
                    ModelState.SelectMany(x => x.Value.Errors.Select(e => $"{x.Key}: {e.ErrorMessage}")));

                return View(viewModel);
            }

            
            if (viewModel == null)
            {
                _logger.LogError("ViewModel es null");
                ModelState.AddModelError(string.Empty, "Los datos del formulario no son válidos.");
                return View(new CategoryCreateViewModel());
            }

            if (string.IsNullOrWhiteSpace(viewModel.Name))
            {
                _logger.LogError("Nombre de categoría es null o vacío");
                ModelState.AddModelError(nameof(viewModel.Name), "El nombre es obligatorio.");
                return View(viewModel);
            }

            try
            {
                _logger.LogInformation("Creando objeto Category. Nombre: {Name}, Descripción: {Description}, IsActive: {IsActive}",
                    viewModel.Name, viewModel.Description ?? "NULL", viewModel.IsActive);

                var category = new Category
                {
                    Name = viewModel.Name?.Trim(),
                    Description = string.IsNullOrWhiteSpace(viewModel.Description) ? null : viewModel.Description.Trim(),
                    IsActive = viewModel.IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _logger.LogInformation("Llamando a _categoryService.CreateAsync");

                
                if (_categoryService == null)
                {
                    _logger.LogError("_categoryService es null");
                    ModelState.AddModelError(string.Empty, "Error interno del sistema.");
                    return View(viewModel);
                }

                var createdCategory = await _categoryService.CreateAsync(category);

                if (createdCategory == null)
                {
                    _logger.LogError("CreateAsync devolvió null");
                    ModelState.AddModelError(string.Empty, "No se pudo crear la categoría.");
                    return View(viewModel);
                }

                TempData["Success"] = "Categoría creada exitosamente.";
                _logger.LogInformation("Categoría creada exitosamente: {Name} con ID: {Id}", createdCategory.Name, createdCategory.Id);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException argEx)
            {
                _logger.LogError(argEx, "Error de argumento al crear categoría: {Name}", viewModel.Name);
                ModelState.AddModelError(string.Empty, $"Error en los datos: {argEx.Message}");
            }
            catch (InvalidOperationException invEx)
            {
                _logger.LogError(invEx, "Error de operación inválida al crear categoría: {Name}", viewModel.Name);
                ModelState.AddModelError(string.Empty, $"Operación no válida: {invEx.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear categoría: {Name}. Tipo de excepción: {ExceptionType}",
                    viewModel.Name, ex.GetType().Name);

                
                var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
                var errorMessage = isDevelopment
                    ? $"Error técnico: {ex.Message}"
                    : "Ocurrió un error al crear la categoría.";

                ModelState.AddModelError(string.Empty, errorMessage);

                TempData["TechnicalError"] = isDevelopment ? ex.ToString() : null;
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            var viewModel = new CategoryEditViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryEditViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var category = new Category
                    {
                        Id = viewModel.Id,
                        Name = viewModel.Name,
                        Description = viewModel.Description,
                        IsActive = viewModel.IsActive
                    };

                    var result = await _categoryService.UpdateAsync(category);
                    if (result == null)
                    {
                        return NotFound();
                    }

                    TempData["Success"] = "Categoría actualizada exitosamente.";
                    _logger.LogInformation("Categoría actualizada: {Name}", category.Name);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar categoría {Id}", id);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la categoría.");
                }
            }
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            var hasNews = await _categoryService.HasNewsAsync(id.Value);
            var viewModel = new CategoryDeleteViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                NewsCount = category.News?.Count ?? 0,
                CanDelete = !hasNews,
                DeleteWarning = hasNews ? "No se puede eliminar esta categoría porque tiene noticias asociadas." : null
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _categoryService.DeleteAsync(id);
                if (!result)
                {
                    TempData["Error"] = "No se puede eliminar la categoría porque tiene noticias asociadas.";
                }
                else
                {
                    TempData["Success"] = "Categoría eliminada exitosamente.";
                    _logger.LogInformation("Categoría eliminada: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar categoría {Id}", id);
                TempData["Error"] = "Ocurrió un error al eliminar la categoría.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}