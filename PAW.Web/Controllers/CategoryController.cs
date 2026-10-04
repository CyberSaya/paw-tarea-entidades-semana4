// =============================================================================
// CategoryController  (capa: PAW.Web - MVC)
// -----------------------------------------------------------------------------
// Controlador de la pagina. Cuando el usuario entra a /Category se ejecuta Index(),
// que pide los datos al ICategoryService y se los pasa a Views/Category/Index.cshtml.
// No confundir con el CategoryController de PAW.API: ese devuelve JSON, este
// devuelve una vista HTML.
// =============================================================================
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        // View(result) busca por convencion Views/Category/Index.cshtml y le pasa
        // la lista como Model.
        public async Task<IActionResult> Index()
        {
            var result = await _categoryService.GetCategoriesAsync();
            return View(result);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
