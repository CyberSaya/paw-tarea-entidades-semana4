// =============================================================================
// UserActionController  (capa: PAW.Web - MVC)
// -----------------------------------------------------------------------------
// Controlador de la pagina. Cuando el usuario entra a /UserAction se ejecuta Index(),
// que pide los datos al IUserActionService y se los pasa a Views/UserAction/Index.cshtml.
// No confundir con el UserActionController de PAW.API: ese devuelve JSON, este
// devuelve una vista HTML.
// =============================================================================
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PAW.Web.Models;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class UserActionController : Controller
    {
        private readonly IUserActionService _userActionService;
        private readonly ILogger<UserActionController> _logger;

        public UserActionController(IUserActionService userActionService, ILogger<UserActionController> logger)
        {
            _userActionService = userActionService;
            _logger = logger;
        }

        // View(result) busca por convencion Views/UserAction/Index.cshtml y le pasa
        // la lista como Model.
        public async Task<IActionResult> Index()
        {
            var result = await _userActionService.GetUserActionsAsync();
            return View(result);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
