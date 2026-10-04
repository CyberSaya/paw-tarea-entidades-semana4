// =============================================================================
// CategoryService  (capa: PAW.Web)
// -----------------------------------------------------------------------------
// La Web NO se conecta a la base de datos. Le pide los datos a la API por HTTP.
// Este servicio arma la URL (BaseUrl de ServiceBase + _path), hace el GET con
// RestProvider y convierte el JSON de respuesta en una lista de CategoryDTO.
// =============================================================================
using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDTO>> GetCategoriesAsync();
}

public class CategoryService : ServiceBase, ICategoryService
{
    // _path debe ser igual al nombre del API Controller (CategoryController -> "Category").
    private const string _path = "Category";
    private readonly IRestProvider _restProvider;

    public CategoryService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<CategoryDTO>> GetCategoriesAsync()
    {
        // SetPathUrl(_path) produce https://localhost:7038/Category
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var categories = await JsonProvider.DeserializeAsync<IEnumerable<CategoryDTO>>(response);
        return categories;
    }
}
