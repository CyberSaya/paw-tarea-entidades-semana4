// =============================================================================
// CategoryRepository  (capa: PAW.DataAccess)
// -----------------------------------------------------------------------------
// El repositorio es la unica capa que habla con la base de datos.
// La interfaz ICategoryRepository dice QUE se puede hacer; la clase CategoryRepository
// hereda de RepositoryBase<Category>, que ya trae el COMO (ReadAsync, CreateAsync,
// UpdateAsync, DeleteAsync, FindAsync...) usando Entity Framework.
// Por eso la clase casi no tiene codigo: todo lo generico vive en la base.
// =============================================================================
using PAW.Models;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

// La interfaz se registra en PAW.API/Program.cs con AddScoped para que el
// API Controller la reciba por inyeccion de dependencias.
public interface ICategoryRepository : IRepositoryBase<Category>
{
    Task<bool> UpsertAsync(Category entity, bool isUpdating);
    Task<bool> CreateAsync(Category entity);
    Task<bool> DeleteAsync(Category entity);
    Task<IEnumerable<Category>> ReadAsync();
    Task<Category> FindAsync(int id);
    Task<bool> UpdateAsync(Category entity);
    Task<bool> UpdateManyAsync(IEnumerable<Category> entities);
    Task<bool> ExistsAsync(Category entity);
}

// No hace falta escribir metodos: RepositoryBase<T> los implementa todos.
public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
{
}
