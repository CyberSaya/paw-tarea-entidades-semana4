// =============================================================================
// UserActionController  (capa: PAW.API)
// -----------------------------------------------------------------------------
// Expone UserAction como servicio REST. Con [Route("[controller]")] la ruta queda
// igual al nombre de la clase sin "Controller":  https://localhost:7038/UserAction
// Flujo: recibe la peticion -> pide los datos al repositorio -> los convierte
// a DTO -> los devuelve en JSON. Se puede probar desde Swagger.
// =============================================================================
using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    // Constructor primario: ASP.NET inyecta el logger y el IUserActionRepository
    // que se registro en Program.cs.
    public class UserActionController(ILogger<UserActionController> logger, IUserActionRepository userActionRepository) : ControllerBase
    {
        // GET /UserAction -> devuelve todos los registros. Este es el endpoint que
        // consume la Web para llenar la tabla del Index.
        [HttpGet(Name = "GetUserActions")]
        public async Task<IEnumerable<UserActionDTO>> GetAll()
        {
            var userActions = await userActionRepository.ReadAsync() ?? [];
            return userActions.Select(UserActionDTO.ConvertFrom);
        }

        // GET /UserAction/{id} -> un solo registro. Si no existe devuelve 404.
        [HttpGet("{id}", Name = "GetUserActionById")]
        public async Task<ActionResult<UserActionDTO>> GetById(decimal id)
        {
            var userAction = await userActionRepository.FindByIdAsync(id);
            if (userAction is null) return NotFound();
            return UserActionDTO.ConvertFrom(userAction);
        }

        // La tabla no tiene llave primaria en la BD, por lo que EF Core la mapea como
        // keyless (HasNoKey) y no permite insertar, actualizar ni borrar con el DbContext.
        // Por eso este controller es solo de lectura.
    }
}
