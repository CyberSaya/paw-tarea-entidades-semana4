// =============================================================================
// ComponentDTO  (capa: PAW.Models)
// -----------------------------------------------------------------------------
// El DTO (Data Transfer Object) es la forma en que Component viaja entre la API y la
// Web. No es la tabla: es una copia con solo los datos que queremos mostrar.
// La entidad Component (carpeta Entities) refleja la tabla de SQL; este DTO es lo que
// se convierte a JSON. Asi la vista nunca depende directamente de la BD.
// =============================================================================
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class ComponentDTO
{
    // [JsonPropertyName] define el nombre del campo en el JSON (camelCase).
    // Id es un Guid que se genera en cada conversion; la vista lo usa en los
    // botones Edit/Details/Delete igual que en Product.
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    // ComponentId es la llave real del registro en la tabla.
    // En esta tabla la llave es numeric(18,0), que en C# es decimal (no int).
    [JsonPropertyName("componentId")]
    public decimal ComponentId { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    // ConvertFrom: entidad (BD) -> DTO. La usa el API Controller antes de
    // devolver los datos. Aqui se mapea cada propiedad de la tabla a su nombre
    // en el DTO.
    public static ComponentDTO ConvertFrom(Component component)
    {
        return new ComponentDTO
        {
            Id = Guid.NewGuid(),
            ComponentId = component.Id,
            Name = component.Name,
            Content = component.Content
        };
    }

    // ConvertTo: DTO -> entidad. Es el camino inverso, para cuando la Web
    // envie datos para guardar.
    public static Component ConvertTo(ComponentDTO componentDTO)
    {
        return new Component
        {
            Id = componentDTO.ComponentId,
            Name = componentDTO.Name,
            Content = componentDTO.Content
        };
    }
}
