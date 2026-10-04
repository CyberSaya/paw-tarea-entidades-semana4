// =============================================================================
// ComponentService  (capa: PAW.Web)
// -----------------------------------------------------------------------------
// La Web NO se conecta a la base de datos. Le pide los datos a la API por HTTP.
// Este servicio arma la URL (BaseUrl de ServiceBase + _path), hace el GET con
// RestProvider y convierte el JSON de respuesta en una lista de ComponentDTO.
// =============================================================================
using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface IComponentService
{
    Task<IEnumerable<ComponentDTO>> GetComponentsAsync();
}

public class ComponentService : ServiceBase, IComponentService
{
    // _path debe ser igual al nombre del API Controller (ComponentController -> "Component").
    private const string _path = "Component";
    private readonly IRestProvider _restProvider;

    public ComponentService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<ComponentDTO>> GetComponentsAsync()
    {
        // SetPathUrl(_path) produce https://localhost:7038/Component
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var components = await JsonProvider.DeserializeAsync<IEnumerable<ComponentDTO>>(response);
        return components;
    }
}
