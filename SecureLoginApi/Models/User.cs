using System.ComponentModel.DataAnnotations;

namespace SecureLoginApi;

public class User
{
    public int Id { get; set; }

    [MaxLength(128)]
    public string Username { get; set; } = default!;
    [MaxLength(256)]
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public bool EmailVerified { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
