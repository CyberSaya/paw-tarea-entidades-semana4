// =============================================================================
// ComponentController  (capa: PAW.API)
// -----------------------------------------------------------------------------
// Expone Component como servicio REST. Con [Route("[controller]")] la ruta queda
// igual al nombre de la clase sin "Controller":  https://localhost:7038/Component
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
    // Constructor primario: ASP.NET inyecta el logger y el IComponentRepository
    // que se registro en Program.cs.
    public class ComponentController(ILogger<ComponentController> logger, IComponentRepository componentRepository) : ControllerBase
    {
        // GET /Component -> devuelve todos los registros. Este es el endpoint que
        // consume la Web para llenar la tabla del Index.
        [HttpGet(Name = "GetComponents")]
        public async Task<IEnumerable<ComponentDTO>> GetAll()
        {
            var components = await componentRepository.ReadAsync() ?? [];
            return components.Select(ComponentDTO.ConvertFrom);
        }

        // GET /Component/{id} -> un solo registro. Si no existe devuelve 404.
        [HttpGet("{id}", Name = "GetComponentById")]
        public async Task<ActionResult<ComponentDTO>> GetById(decimal id)
        {
            // FindAsync(int) de la base no sirve con llave decimal, por eso se usa
            // FindByIdAsync, definido en el repositorio de esta entidad.
            var component = await componentRepository.FindByIdAsync(id);
            if (component is null) return NotFound();
            return ComponentDTO.ConvertFrom(component);
        }

        // POST -> guarda una lista. Si la llave es mayor que 0 el registro ya
        // existe y se actualiza; si es 0 es nuevo y se inserta.
        [HttpPost]
        public async Task<bool> Save([FromBody] IEnumerable<Component> Components)
        {
            foreach (var p in Components)
            {
                if (p.Id > 0)
                    await componentRepository.UpdateAsync(p);
                else await componentRepository.CreateAsync(p);
            }

            return true;
        }

        // DELETE -> borra el registro que llega en el body.
        [HttpDelete]
        public async Task<bool> Delete(Component Component)
        {
            return await componentRepository.DeleteAsync(Component);
        }
    }
}
