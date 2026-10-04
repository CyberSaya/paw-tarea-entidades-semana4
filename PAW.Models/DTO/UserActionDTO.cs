// =============================================================================
// UserActionDTO  (capa: PAW.Models)
// -----------------------------------------------------------------------------
// El DTO (Data Transfer Object) es la forma en que UserAction viaja entre la API y la
// Web. No es la tabla: es una copia con solo los datos que queremos mostrar.
// La entidad UserAction (carpeta Entities) refleja la tabla de SQL; este DTO es lo que
// se convierte a JSON. Asi la vista nunca depende directamente de la BD.
// =============================================================================
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class UserActionDTO
{
    // [JsonPropertyName] define el nombre del campo en el JSON (camelCase).
    // Id es un Guid que se genera en cada conversion; la vista lo usa en los
    // botones Edit/Details/Delete igual que en Product.
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    // UserActionId es la llave real del registro en la tabla.
    // En esta tabla la columna Id permite NULL, por eso el tipo es decimal?.
    [JsonPropertyName("userActionId")]
    public decimal? UserActionId { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    // ConvertFrom: entidad (BD) -> DTO. La usa el API Controller antes de
    // devolver los datos. Aqui se mapea cada propiedad de la tabla a su nombre
    // en el DTO.
    public static UserActionDTO ConvertFrom(UserAction userAction)
    {
        return new UserActionDTO
        {
            Id = Guid.NewGuid(),
            UserActionId = userAction.Id,
            Name = userAction.Name,
            Description = userAction.Description
        };
    }

    // ConvertTo: DTO -> entidad. Es el camino inverso, para cuando la Web
    // envie datos para guardar.
    public static UserAction ConvertTo(UserActionDTO userActionDTO)
    {
        return new UserAction
        {
            Id = userActionDTO.UserActionId,
            Name = userActionDTO.Name,
            Description = userActionDTO.Description
        };
    }
}
