using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class PawTaskDTO
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    [JsonPropertyName("pawTaskId")]
    public int PawTaskId { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    [JsonPropertyName("status")]
    public string? Status { get; set; }
    [JsonPropertyName("dueDate")]
    public DateTime? DueDate { get; set; }
    [JsonPropertyName("createdDate")]
    public DateTime? CreatedDate { get; set; }
    [JsonPropertyName("modifiedBy")]
    public string? ModifiedBy { get; set; }
    [JsonPropertyName("modifiedDate")]
    public DateTime? ModifiedDate { get; set; }

    public static PawTaskDTO ConvertFrom(PawTask pawTask)
    {
        return new PawTaskDTO
        {
            Id = Guid.NewGuid(),
            PawTaskId = pawTask.Id,
            Name = pawTask.Name,
            Description = pawTask.Description,
            Status = pawTask.Status,
            DueDate = pawTask.DueDate,
            CreatedDate = pawTask.CreatedAt,
            ModifiedBy = pawTask.ModifiedBy,
            ModifiedDate = pawTask.LastModified
        };
    }

    public static PawTask ConvertTo(PawTaskDTO pawTaskDTO)
    {
        return new PawTask
        {
            Id = pawTaskDTO.PawTaskId,
            Name = pawTaskDTO.Name,
            Description = pawTaskDTO.Description,
            Status = pawTaskDTO.Status,
            DueDate = pawTaskDTO.DueDate,
            CreatedAt = pawTaskDTO.CreatedDate,
            ModifiedBy = pawTaskDTO.ModifiedBy,
            LastModified = pawTaskDTO.ModifiedDate
        };
    }
}
