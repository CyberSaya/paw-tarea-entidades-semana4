// =============================================================================
// CategoryDTO  (capa: PAW.Models)
// -----------------------------------------------------------------------------
// El DTO (Data Transfer Object) es la forma en que Category viaja entre la API y la
// Web. No es la tabla: es una copia con solo los datos que queremos mostrar.
// La entidad Category (carpeta Entities) refleja la tabla de SQL; este DTO es lo que
// se convierte a JSON. Asi la vista nunca depende directamente de la BD.
// =============================================================================
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class CategoryDTO
{
    // [JsonPropertyName] define el nombre del campo en el JSON (camelCase).
    // Id es un Guid que se genera en cada conversion; la vista lo usa en los
    // botones Edit/Details/Delete igual que en Product.
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    // CategoryId es la llave real del registro en la tabla.
    [JsonPropertyName("categoryId")]
    public int CategoryId { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    [JsonPropertyName("modifiedBy")]
    public string? ModifiedBy { get; set; }
    [JsonPropertyName("modifiedDate")]
    public DateTime? ModifiedDate { get; set; }

    // ConvertFrom: entidad (BD) -> DTO. La usa el API Controller antes de
    // devolver los datos. Aqui se mapea cada propiedad de la tabla a su nombre
    // en el DTO.
    public static CategoryDTO ConvertFrom(Category category)
    {
        return new CategoryDTO
        {
            Id = Guid.NewGuid(),
            CategoryId = category.CategoryId,
            Name = category.CategoryName,
            Description = category.Description,
            ModifiedBy = category.ModifiedBy,
            ModifiedDate = category.LastModified
        };
    }

    // ConvertTo: DTO -> entidad. Es el camino inverso, para cuando la Web
    // envie datos para guardar.
    public static Category ConvertTo(CategoryDTO categoryDTO)
    {
        return new Category
        {
            CategoryId = categoryDTO.CategoryId,
            CategoryName = categoryDTO.Name,
            Description = categoryDTO.Description,
            ModifiedBy = categoryDTO.ModifiedBy,
            LastModified = categoryDTO.ModifiedDate
        };
    }
}
