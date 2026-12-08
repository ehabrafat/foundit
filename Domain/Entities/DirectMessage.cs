namespace Domain.Entities;

public sealed class DirectMessage : BaseEntity
{
    private DirectMessage() { }

    public DirectMessage(int senderUserId, int recipientUserId, string senderName, string content)
    {
        SenderUserId = senderUserId;
        RecipientUserId = recipientUserId;
        SenderName = senderName;
        Content = content;
    }

    public int SenderUserId { get; private set; }
    public User Sender { get; private set; } = default!;
    public int RecipientUserId { get; private set; }
    public User Recipient { get; private set; } = default!;
    public string SenderName { get; private set; } = default!;
    public string Content { get; private set; } = default!;
}
