namespace FounditAi.Contracts;

public sealed record ChatMessageDto(
    int Id,
    int SenderId,
    int RecipientId,
    string SenderName,
    string Message,
    DateTime SentAtUtc);

public sealed record PagedChatMessagesResponse(
    IReadOnlyList<ChatMessageDto> Messages,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasOlderMessages,
    bool HasNewerMessages);
