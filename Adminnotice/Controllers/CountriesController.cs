using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminNoticias.Services;
using AdminNoticias.Models;

namespace AdminNoticias.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class CountriesController : Controller
    {
        private readonly ICountryService _countryService;
        private readonly ILogger<CountriesController> _logger;

        public CountriesController(ICountryService countryService, ILogger<CountriesController> logger)
        {
            _countryService = countryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var paises = await _countryService.GetAllAsync();
            return View(paises);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _countryService.GetByIdAsync(id.Value);
            if (pais == null) return NotFound();

            return View(pais);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Country pais)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _countryService.CreateAsync(pais);
                    TempData["Success"] = "País creado exitosamente.";
                    _logger.LogInformation("País creado: {Name}", pais.Name);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al crear país");
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el país.");
                }
            }
            return View(pais);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _countryService.GetByIdAsync(id.Value);
            if (pais == null) return NotFound();

            return View(pais);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Country pais)
        {
            if (id != pais.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _countryService.UpdateAsync(pais);
                    if (result == null)
                    {
                        return NotFound();
                    }

                    TempData["Success"] = "País actualizado exitosamente.";
                    _logger.LogInformation("País actualizado: {Name}", pais.Name);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar país {Id}", id);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el país.");
                }
            }
            return View(pais);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pais = await _countryService.GetByIdAsync(id.Value);
            if (pais == null) return NotFound();

            return View(pais);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _countryService.DeleteAsync(id);
                if (!result)
                {
                    TempData["Error"] = "No se puede eliminar el país porque tiene noticias asociadas.";
                }
                else
                {
                    TempData["Success"] = "País eliminado exitosamente.";
                    _logger.LogInformation("País eliminado: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar país {Id}", id);
                TempData["Error"] = "Ocurrió un error al eliminar el país.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
