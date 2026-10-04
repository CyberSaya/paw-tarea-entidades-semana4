// =============================================================================
// UserActionRepository  (capa: PAW.DataAccess)
// -----------------------------------------------------------------------------
// El repositorio es la unica capa que habla con la base de datos.
// La interfaz IUserActionRepository dice QUE se puede hacer; la clase UserActionRepository
// hereda de RepositoryBase<UserAction>, que ya trae el COMO (ReadAsync, CreateAsync,
// UpdateAsync, DeleteAsync, FindAsync...) usando Entity Framework.
// Por eso la clase casi no tiene codigo: todo lo generico vive en la base.
// =============================================================================
using Microsoft.EntityFrameworkCore;
using PAW.Models;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

// La interfaz se registra en PAW.API/Program.cs con AddScoped para que el
// API Controller la reciba por inyeccion de dependencias.
public interface IUserActionRepository : IRepositoryBase<UserAction>
{
    Task<bool> UpsertAsync(UserAction entity, bool isUpdating);
    Task<bool> CreateAsync(UserAction entity);
    Task<bool> DeleteAsync(UserAction entity);
    Task<IEnumerable<UserAction>> ReadAsync();
    Task<UserAction> FindAsync(int id);
    Task<bool> UpdateAsync(UserAction entity);
    Task<bool> UpdateManyAsync(IEnumerable<UserAction> entities);
    Task<bool> ExistsAsync(UserAction entity);
    Task<UserAction?> FindByIdAsync(decimal id);
}

public class UserActionRepository : RepositoryBase<UserAction>, IUserActionRepository
{
    // Esta tabla no tiene llave primaria (HasNoKey), por eso FindAsync no funciona y se busca por Id.
    public async Task<UserAction?> FindByIdAsync(decimal id)
    {
        return await DbContext.Set<UserAction>().FirstOrDefaultAsync(x => x.Id == id);
    }
}
