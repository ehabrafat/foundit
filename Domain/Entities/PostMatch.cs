namespace Domain.Entities;

public sealed class PostMatch : BaseEntity
{
    private PostMatch() { }

    public PostMatch(int lostPostId, int foundPostId, int userId, double distance)
    {
        LostPostId = lostPostId;
        FoundPostId = foundPostId;
        UserId = userId;
        Distance = distance;
    }

    public int LostPostId { get; private set; }
    public Post LostPost { get; private set; } = default!;
    public int FoundPostId { get; private set; }
    public Post FoundPost { get; private set; } = default!;
    public int UserId { get; private set; }
    public User User { get; private set; } = default!;
    public double Distance { get; private set; }
}
