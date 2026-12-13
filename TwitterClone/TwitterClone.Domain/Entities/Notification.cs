
namespace TwitterClone.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid ActorId { get; set; }
    public string Type { get; set; }
    public string Content { get; set; }
    public bool IsRead { get; set; }

    public Notification()
        : base()
    {
        Type = string.Empty;
        Content = string.Empty;
        IsRead = false;
    }

    public Notification(
        Guid userId,
        Guid actorId,
        string type,
        string content
    ) : base()
    {
        UserId = userId;
        ActorId = actorId;
        Type = type;
        Content = content;
        IsRead = false;
    }
}
