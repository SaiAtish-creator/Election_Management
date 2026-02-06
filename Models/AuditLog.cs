public class AuditLog
{
    public int Id { get; set; }
    public string Action { get; set; }     // VOTE_CAST, LOGIN, RESULT_DECLARED
    public string EntityName { get; set; }
    public int EntityId { get; set; }
    public string IpAddress { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; }
}
