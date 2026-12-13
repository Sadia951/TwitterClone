
namespace TwitterClone.Domain.Entities;

public class CommentNotification : Notification
{
    public CommentNotification(
        Guid userId,
        Guid actorId,
        string content
    ) : base(userId, actorId, "Comment", content)
    {
    }
}
