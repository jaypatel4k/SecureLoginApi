namespace SecureLoginApi;

public class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public bool Revoked { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = default!;
}
