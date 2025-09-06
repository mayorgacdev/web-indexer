namespace WebIndexer.Shared.Domain;

public abstract class AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = Environment.UserName ?? "System";
    public string? UpdatedBy { get; set; } = Environment.UserName ?? "System";
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
