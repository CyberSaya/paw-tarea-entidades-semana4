// =============================================================================
// UserActionService  (capa: PAW.Web)
// -----------------------------------------------------------------------------
// La Web NO se conecta a la base de datos. Le pide los datos a la API por HTTP.
// Este servicio arma la URL (BaseUrl de ServiceBase + _path), hace el GET con
// RestProvider y convierte el JSON de respuesta en una lista de UserActionDTO.
// =============================================================================
using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface IUserActionService
{
    Task<IEnumerable<UserActionDTO>> GetUserActionsAsync();
}

public class UserActionService : ServiceBase, IUserActionService
{
    // _path debe ser igual al nombre del API Controller (UserActionController -> "UserAction").
    private const string _path = "UserAction";
    private readonly IRestProvider _restProvider;

    public UserActionService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<UserActionDTO>> GetUserActionsAsync()
    {
        // SetPathUrl(_path) produce https://localhost:7038/UserAction
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var userActions = await JsonProvider.DeserializeAsync<IEnumerable<UserActionDTO>>(response);
        return userActions;
    }
}
