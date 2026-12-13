
namespace TwitterClone.Domain.Entities;

public class Message : BaseEntity
{
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public string Content { get; set; }
    public bool IsRead { get; set; }

    public Message()
    {
        Content = string.Empty;
        IsRead = false;
    }

    public Message(Guid senderId, Guid receiverId, string content)
    {
        SenderId = senderId;
        ReceiverId = receiverId;
        Content = content;
        IsRead = false;
    }
}
