
namespace TwitterClone.Domain.Entities;

public class Bookmark : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TweetId { get; set; }

    public Bookmark()
    {
    }

    public Bookmark(Guid userId, Guid tweetId)
    {
        UserId = userId;
        TweetId = tweetId;
    }
}
