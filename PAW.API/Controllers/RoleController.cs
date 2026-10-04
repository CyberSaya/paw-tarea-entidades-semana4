using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoleController(ILogger<RoleController> logger, IRoleRepository roleRepository) : ControllerBase
    {
        [HttpGet(Name = "GetRoles")]
        public async Task<IEnumerable<RoleDTO>> GetAll()
        {
            var roles = await roleRepository.ReadAsync() ?? [];
            return roles.Select(RoleDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetRoleById")]
        public async Task<ActionResult<RoleDTO>> GetById(int id)
        {
            var role = await roleRepository.FindAsync(id);
            if (role is null) return NotFound();
            return RoleDTO.ConvertFrom(role);
        }

        [HttpPost]
        public async Task<bool> Save([FromBody] IEnumerable<Role> Roles)
        {
            foreach (var p in Roles)
            {
                if (p.RoleId > 0)
                    await roleRepository.UpdateAsync(p);
                else await roleRepository.CreateAsync(p);
            }

            return true;
        }

        [HttpDelete]
        public async Task<bool> Delete(Role Role)
        {
            return await roleRepository.DeleteAsync(Role);
        }
    }
}
