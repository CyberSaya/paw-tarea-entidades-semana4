using Microsoft.EntityFrameworkCore;
using PAW.Models;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface IUserRoleRepository : IRepositoryBase<UserRole>
{
    Task<bool> UpsertAsync(UserRole entity, bool isUpdating);
    Task<bool> CreateAsync(UserRole entity);
    Task<bool> DeleteAsync(UserRole entity);
    Task<IEnumerable<UserRole>> ReadAsync();
    Task<UserRole> FindAsync(int id);
    Task<bool> UpdateAsync(UserRole entity);
    Task<bool> UpdateManyAsync(IEnumerable<UserRole> entities);
    Task<bool> ExistsAsync(UserRole entity);
    Task<UserRole?> FindByIdAsync(decimal id);
}

public class UserRoleRepository : RepositoryBase<UserRole>, IUserRoleRepository
{
    // Esta tabla no tiene llave primaria (HasNoKey), por eso FindAsync no funciona y se busca por Id.
    public async Task<UserRole?> FindByIdAsync(decimal id)
    {
        return await DbContext.Set<UserRole>().FirstOrDefaultAsync(x => x.Id == id);
    }
}
