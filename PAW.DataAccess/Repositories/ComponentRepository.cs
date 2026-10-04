// =============================================================================
// ComponentRepository  (capa: PAW.DataAccess)
// -----------------------------------------------------------------------------
// El repositorio es la unica capa que habla con la base de datos.
// La interfaz IComponentRepository dice QUE se puede hacer; la clase ComponentRepository
// hereda de RepositoryBase<Component>, que ya trae el COMO (ReadAsync, CreateAsync,
// UpdateAsync, DeleteAsync, FindAsync...) usando Entity Framework.
// Por eso la clase casi no tiene codigo: todo lo generico vive en la base.
// =============================================================================
using Microsoft.EntityFrameworkCore;
using PAW.Models;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

// La interfaz se registra en PAW.API/Program.cs con AddScoped para que el
// API Controller la reciba por inyeccion de dependencias.
public interface IComponentRepository : IRepositoryBase<Component>
{
    Task<bool> UpsertAsync(Component entity, bool isUpdating);
    Task<bool> CreateAsync(Component entity);
    Task<bool> DeleteAsync(Component entity);
    Task<IEnumerable<Component>> ReadAsync();
    Task<Component> FindAsync(int id);
    Task<bool> UpdateAsync(Component entity);
    Task<bool> UpdateManyAsync(IEnumerable<Component> entities);
    Task<bool> ExistsAsync(Component entity);
    Task<Component?> FindByIdAsync(decimal id);
}

public class ComponentRepository : RepositoryBase<Component>, IComponentRepository
{
    // La llave de esta tabla es numeric(18,0) (decimal), por eso FindAsync(int) no aplica.
    public async Task<Component?> FindByIdAsync(decimal id)
    {
        return await DbContext.Set<Component>().FirstOrDefaultAsync(x => x.Id == id);
    }
}
