using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class UserDTO
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    [JsonPropertyName("userId")]
    public int UserId { get; set; }
    [JsonPropertyName("username")]
    public string? Username { get; set; }
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    [JsonPropertyName("roleId")]
    public int? RoleId { get; set; }
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; set; }
    [JsonPropertyName("createdDate")]
    public DateTime? CreatedDate { get; set; }
    [JsonPropertyName("modifiedBy")]
    public string? ModifiedBy { get; set; }
    [JsonPropertyName("modifiedDate")]
    public DateTime? ModifiedDate { get; set; }

    public static UserDTO ConvertFrom(User user)
    {
        return new UserDTO
        {
            Id = Guid.NewGuid(),
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            RoleId = user.RoleId,
            IsActive = user.IsActive,
            CreatedDate = user.CreatedAt,
            ModifiedBy = user.ModifiedBy,
            ModifiedDate = user.LastModified
        };
    }

    // PasswordHash no se expone en el DTO por seguridad.
    // Ojo: al convertir de vuelta, PasswordHash queda en null.
    public static User ConvertTo(UserDTO userDTO)
    {
        return new User
        {
            UserId = userDTO.UserId,
            Username = userDTO.Username,
            Email = userDTO.Email,
            RoleId = userDTO.RoleId,
            IsActive = userDTO.IsActive,
            CreatedAt = userDTO.CreatedDate,
            ModifiedBy = userDTO.ModifiedBy,
            LastModified = userDTO.ModifiedDate
        };
    }
}
