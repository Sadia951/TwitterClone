
namespace TwitterClone.Domain.Entities;

public class SystemNotification : Notification
{
    public SystemNotification(
        Guid userId,
        Guid actorId,
        string content
    ) : base(userId, actorId, "System", content)
    {
    }
}
