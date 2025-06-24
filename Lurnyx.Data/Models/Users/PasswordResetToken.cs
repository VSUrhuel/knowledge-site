using Lurnyx.Data.Models;

public class PasswordResetToken : BaseAuditableEntity
{
    public int Id { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
}   