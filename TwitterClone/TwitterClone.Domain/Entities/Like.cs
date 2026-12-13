
namespace TwitterClone.Domain.Entities;

public class Like : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TweetId { get; set; }

    public Like()
    {
    }

    public Like(Guid userId, Guid tweetId)
    {
        UserId = userId;
        TweetId = tweetId;
    }
}
