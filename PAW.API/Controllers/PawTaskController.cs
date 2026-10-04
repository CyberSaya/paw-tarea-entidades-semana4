using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PawTaskController(ILogger<PawTaskController> logger, IPawTaskRepository pawTaskRepository) : ControllerBase
    {
        [HttpGet(Name = "GetPawTasks")]
        public async Task<IEnumerable<PawTaskDTO>> GetAll()
        {
            var pawTasks = await pawTaskRepository.ReadAsync() ?? [];
            return pawTasks.Select(PawTaskDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetPawTaskById")]
        public async Task<ActionResult<PawTaskDTO>> GetById(int id)
        {
            var pawTask = await pawTaskRepository.FindAsync(id);
            if (pawTask is null) return NotFound();
            return PawTaskDTO.ConvertFrom(pawTask);
        }

        [HttpPost]
        public async Task<bool> Save([FromBody] IEnumerable<PawTask> PawTasks)
        {
            foreach (var p in PawTasks)
            {
                if (p.Id > 0)
                    await pawTaskRepository.UpdateAsync(p);
                else await pawTaskRepository.CreateAsync(p);
            }

            return true;
        }

        [HttpDelete]
        public async Task<bool> Delete(PawTask PawTask)
        {
            return await pawTaskRepository.DeleteAsync(PawTask);
        }
    }
}
