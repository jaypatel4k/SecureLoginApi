namespace SecureLoginApi;

public class LoginAudit
{
    public int Id { get; set; }
    public DateTime AttemptAt { get; set; } = DateTime.UtcNow;
    public string? UsernameOrEmail { get; set; }
    public bool Success { get; set; }
    public string? Ip { get; set; }
    public string? UserAgent { get; set; }
    public int? UserId { get; set; }
}
