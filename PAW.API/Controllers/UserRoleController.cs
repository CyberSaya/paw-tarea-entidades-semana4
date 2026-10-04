using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserRoleController(ILogger<UserRoleController> logger, IUserRoleRepository userRoleRepository) : ControllerBase
    {
        [HttpGet(Name = "GetUserRoles")]
        public async Task<IEnumerable<UserRoleDTO>> GetAll()
        {
            var userRoles = await userRoleRepository.ReadAsync() ?? [];
            return userRoles.Select(UserRoleDTO.ConvertFrom);
        }

        [HttpGet("{id}", Name = "GetUserRoleById")]
        public async Task<ActionResult<UserRoleDTO>> GetById(decimal id)
        {
            var userRole = await userRoleRepository.FindByIdAsync(id);
            if (userRole is null) return NotFound();
            return UserRoleDTO.ConvertFrom(userRole);
        }

        // La tabla no tiene llave primaria en la BD, por lo que EF Core la mapea como
        // keyless (HasNoKey) y no permite insertar, actualizar ni borrar con el DbContext.
        // Por eso este controller es solo de lectura.
    }
}
