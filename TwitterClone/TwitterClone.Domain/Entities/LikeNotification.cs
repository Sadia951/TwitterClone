
namespace TwitterClone.Domain.Entities;

public class LikeNotification : Notification
{
    public LikeNotification(
        Guid userId,
        Guid actorId,
        string content
    ) : base(userId, actorId, "Like", content)
    {
    }
}
