
namespace TwitterClone.Domain.Entities;

public class FriendRequestNotification : Notification
{
    public FriendRequestNotification(
        Guid userId,
        Guid actorId,
        string content
    ) : base(userId, actorId, "FriendRequest", content)
    {
    }
}
