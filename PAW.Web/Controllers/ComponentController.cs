// =============================================================================
// ComponentController  (capa: PAW.Web - MVC)
// -----------------------------------------------------------------------------
// Controlador de la pagina. Cuando el usuario entra a /Component se ejecuta Index(),
// que pide los datos al IComponentService y se los pasa a Views/Component/Index.cshtml.
// No confundir con el ComponentController de PAW.API: ese devuelve JSON, este
// devuelve una vista HTML.
// =============================================================================
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class ComponentController : Controller
    {
        private readonly IComponentService _componentService;
        private readonly ILogger<ComponentController> _logger;

        public ComponentController(IComponentService componentService, ILogger<ComponentController> logger)
        {
            _componentService = componentService;
            _logger = logger;
        }

        // View(result) busca por convencion Views/Component/Index.cshtml y le pasa
        // la lista como Model.
        public async Task<IActionResult> Index()
        {
            var result = await _componentService.GetComponentsAsync();
            return View(result);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
