using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdminNoticias.Services;
using AdminNoticias.Models;
using AdminNoticias.ViewModels;
using System.Security.Claims;

namespace AdminNoticias.Controllers
{
    [Authorize(Policy = "EditorOrAdmin")]
    public class NewsController : Controller
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ICountryService _countryService;
        private readonly ILogger<NewsController> _logger;

        public NewsController(
            INewsService newsService,
            ICategoryService categoryService,
            ICountryService countryService,
            ILogger<NewsController> logger)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _countryService = countryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            IEnumerable<News> noticias;

            if (!string.IsNullOrEmpty(search))
            {
                noticias = await _newsService.SearchAsync(search);
                if (userRole != "Administrator")
                {
                    noticias = noticias.Where(n => n.AuthorId == userId);
                }
            }
            else
            {
                noticias = userRole == "Administrator"
                    ? await _newsService.GetAllAsync()
                    : await _newsService.GetByAuthorAsync(userId);
            }

            var viewModel = new NewsIndexViewModel
            {
                SearchTerm = search,
                News = noticias.Select(n => new NewsListItemViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Summary = n.Summary,
                    ImageUrl = n.ImageUrl,
                    IsPublished = n.IsPublished,
                    PublishedAt = n.PublishedAt,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt,
                    AuthorName = n.Author?.Username ?? "Usuario desconocido",
                    CategoryName = n.Category?.Name ?? "Sin categoría",
                    CountryName = n.Country?.Name ?? "Sin país"
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var noticia = await _newsService.GetByIdAsync(id.Value);
            if (noticia == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id.Value, userId, userRole))
            {
                return Forbid();
            }

            return View(noticia);
        }

        public async Task<IActionResult> Create()
        {
            await LoadSelectLists();
            var viewModel = new NewsCreateViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                    var noticia = new News
                    {
                        Title = viewModel.Title,
                        Summary = viewModel.Summary,
                        Content = viewModel.Content,
                        ImageUrl = viewModel.ImageUrl,
                        IsPublished = viewModel.IsPublished,
                        CategoryId = viewModel.CategoryId,
                        CountryId = viewModel.CountryId,
                        AuthorId = userId
                    };

                    await _newsService.CreateAsync(noticia);

                    TempData["Success"] = "Noticia creada exitosamente.";
                    _logger.LogInformation("Noticia creada: {Title} por usuario {UserId}", noticia.Title, userId);

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al crear noticia");
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al crear la noticia.");
                }
            }

            await LoadSelectLists();
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var noticia = await _newsService.GetByIdAsync(id.Value);
            if (noticia == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id.Value, userId, userRole))
            {
                return Forbid();
            }

            var viewModel = new NewsEditViewModel
            {
                Id = noticia.Id,
                Title = noticia.Title,
                Summary = noticia.Summary,
                Content = noticia.Content,
                ImageUrl = noticia.ImageUrl,
                IsPublished = noticia.IsPublished,
                CategoryId = noticia.CategoryId,
                CountryId = noticia.CountryId
            };

            await LoadSelectLists();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsEditViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id, userId, userRole))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var noticia = new News
                    {
                        Id = viewModel.Id,
                        Title = viewModel.Title,
                        Summary = viewModel.Summary,
                        Content = viewModel.Content,
                        ImageUrl = viewModel.ImageUrl,
                        IsPublished = viewModel.IsPublished,
                        CategoryId = viewModel.CategoryId,
                        CountryId = viewModel.CountryId
                    };

                    var result = await _newsService.UpdateAsync(noticia);
                    if (result == null)
                    {
                        return NotFound();
                    }

                    TempData["Success"] = "Noticia actualizada exitosamente.";
                    _logger.LogInformation("Noticia actualizada: {Title} por usuario {UserId}", noticia.Title, userId);

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar noticia {Id}", id);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la noticia.");
                }
            }

            await LoadSelectLists();
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var noticia = await _newsService.GetByIdAsync(id.Value);
            if (noticia == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id.Value, userId, userRole))
            {
                return Forbid();
            }

            var viewModel = new NewsDeleteViewModel
            {
                Id = noticia.Id,
                Title = noticia.Title,
                Summary = noticia.Summary,
                Content = noticia.Content,
                ImageUrl = noticia.ImageUrl,
                IsPublished = noticia.IsPublished,
                PublishedAt = noticia.PublishedAt,
                CreatedAt = noticia.CreatedAt,
                UpdatedAt = noticia.UpdatedAt,
                AuthorName = noticia.Author?.Username ?? "Usuario desconocido",
                CategoryName = noticia.Category?.Name ?? "Sin categoría",
                CountryName = noticia.Country?.Name ?? "Sin país"
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id, userId, userRole))
            {
                return Forbid();
            }

            try
            {
                var result = await _newsService.DeleteAsync(id);
                if (!result)
                {
                    TempData["Error"] = "No se pudo eliminar la noticia.";
                }
                else
                {
                    TempData["Success"] = "Noticia eliminada exitosamente.";
                    _logger.LogInformation("Noticia eliminada: {Id} por usuario {UserId}", id, userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar noticia {Id}", id);
                TempData["Error"] = "Ocurrió un error al eliminar la noticia.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            if (!await _newsService.CanUserEditNewsAsync(id, userId, userRole))
            {
                return Forbid();
            }

            try
            {
                var result = await _newsService.TogglePublishAsync(id);
                if (result)
                {
                    var noticia = await _newsService.GetByIdAsync(id);
                    var mensaje = noticia?.IsPublished == true ? "publicada" : "despublicada";
                    TempData["Success"] = $"Noticia {mensaje} exitosamente.";
                    _logger.LogInformation("Noticia {Action}: {Id} por usuario {UserId}", mensaje, id, userId);
                }
                else
                {
                    TempData["Error"] = "No se pudo cambiar el estado de la noticia.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de publicación de noticia {Id}", id);
                TempData["Error"] = "Ocurrió un error al cambiar el estado de la noticia.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectLists()
        {
            ViewData["CategoryId"] = new SelectList(await _categoryService.GetActiveAsync(), "Id", "Name");
            ViewData["CountryId"] = new SelectList(await _countryService.GetActiveAsync(), "Id", "Name");
        }
    }
}
