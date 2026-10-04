// =============================================================================
// CategoryController  (capa: PAW.API)
// -----------------------------------------------------------------------------
// Expone Category como servicio REST. Con [Route("[controller]")] la ruta queda
// igual al nombre de la clase sin "Controller":  https://localhost:7038/Category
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
    // Constructor primario: ASP.NET inyecta el logger y el ICategoryRepository
    // que se registro en Program.cs.
    public class CategoryController(ILogger<CategoryController> logger, ICategoryRepository categoryRepository) : ControllerBase
    {
        // GET /Category -> devuelve todos los registros. Este es el endpoint que
        // consume la Web para llenar la tabla del Index.
        [HttpGet(Name = "GetCategories")]
        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            var categories = await categoryRepository.ReadAsync() ?? [];
            return categories.Select(CategoryDTO.ConvertFrom);
        }

        // GET /Category/{id} -> un solo registro. Si no existe devuelve 404.
        [HttpGet("{id:int}", Name = "GetCategoryById")]
        public async Task<ActionResult<CategoryDTO>> GetById(int id)
        {
            var category = await categoryRepository.FindAsync(id);
            if (category is null) return NotFound();
            return CategoryDTO.ConvertFrom(category);
        }

        // POST -> guarda una lista. Si la llave es mayor que 0 el registro ya
        // existe y se actualiza; si es 0 es nuevo y se inserta.
        [HttpPost]
        public async Task<bool> Save([FromBody] IEnumerable<Category> Categories)
        {
            foreach (var p in Categories)
            {
                if (p.CategoryId > 0)
                    await categoryRepository.UpdateAsync(p);
                else await categoryRepository.CreateAsync(p);
            }

            return true;
        }

        // DELETE -> borra el registro que llega en el body.
        [HttpDelete]
        public async Task<bool> Delete(Category Category)
        {
            return await categoryRepository.DeleteAsync(Category);
        }
    }
}
