using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminNoticias.Services;
using AdminNoticias.ViewModels;
using System.Security.Claims;

namespace AdminNoticias.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ICountryService _countryService;
        private readonly IUserService _userService;

        public HomeController(
            INewsService newsService,
            ICategoryService categoryService,
            ICountryService countryService,
            IUserService userService)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _countryService = countryService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;

            var viewModel = new DashboardViewModel();

           
            viewModel.TotalCategorias = (await _categoryService.GetAllAsync()).Count();
            viewModel.TotalPaises = (await _countryService.GetAllAsync()).Count();
            viewModel.TotalUsuarios = (await _userService.GetAllAsync()).Count();

            if (userRole == "Administrator")
            {
                var todasLasNoticias = await _newsService.GetAllAsync();
                viewModel.TotalNoticias = todasLasNoticias.Count();
                viewModel.NoticiasPublicadas = todasLasNoticias.Count(n => n.IsPublished);
                viewModel.NoticiasBorradores = todasLasNoticias.Count(n => !n.IsPublished);
                viewModel.UltimasNoticias = todasLasNoticias.Take(5).ToList();
            }
            else
            {
                var noticiasDelUsuario = await _newsService.GetByAuthorAsync(userId);
                viewModel.TotalNoticias = noticiasDelUsuario.Count();
                viewModel.NoticiasPublicadas = noticiasDelUsuario.Count(n => n.IsPublished);
                viewModel.NoticiasBorradores = noticiasDelUsuario.Count(n => !n.IsPublished);
                viewModel.UltimasNoticias = noticiasDelUsuario.Take(5).ToList();
            }

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
