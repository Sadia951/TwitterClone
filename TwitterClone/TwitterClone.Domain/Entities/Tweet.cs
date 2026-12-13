
namespace TwitterClone.Domain.Entities;

public class Tweet : BaseEntity
{
    public Guid UserId { get; set; }
    public string Content { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Tweet()
    {
        Content = string.Empty;
    }

    public Tweet(Guid userId, string content)
    {
        UserId = userId;
        Content = content;
    }
}
