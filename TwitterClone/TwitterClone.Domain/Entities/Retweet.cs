
namespace TwitterClone.Domain.Entities;

public class Retweet : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TweetId { get; set; }

    public Retweet()
    {
    }

    public Retweet(Guid userId, Guid tweetId)
    {
        UserId = userId;
        TweetId = tweetId;
    }
}
