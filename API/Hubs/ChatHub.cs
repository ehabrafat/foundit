using System.Globalization;
using System.Security.Claims;
using Domain.Entities;
using FounditAi.Contracts;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FounditAi.Hubs;

[Authorize]
public sealed class ChatHub(ApiDbContext dbContext) : Hub
{
    private const int MaxMessageLength = 1000;

    public async Task JoinChat(int otherUserId)
    {
        var userId = GetUserId();
        await EnsureOtherUserExistsAsync(userId, otherUserId);

        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(userId, otherUserId));
    }

    public async Task SendMessage(int recipientUserId, string message)
    {
        var userId = GetUserId();
        await EnsureOtherUserExistsAsync(userId, recipientUserId);

        var text = message?.Trim();
        if (string.IsNullOrWhiteSpace(text) || text.Length > MaxMessageLength)
            throw new HubException($"Messages must be between 1 and {MaxMessageLength} characters.");

        var savedMessage = new DirectMessage(
            userId,
            recipientUserId,
            Context.User?.FindFirstValue(ClaimTypes.Name) ?? "User",
            text);
        dbContext.DirectMessages.Add(savedMessage);
        await dbContext.SaveChangesAsync(Context.ConnectionAborted);

        var chatMessage = ToDto(savedMessage);

        var groupName = GetGroupName(userId, recipientUserId);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        await Clients.Group(groupName).SendAsync("ReceiveMessage", chatMessage);
    }

    private int GetUserId()
    {
        if (int.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return userId;

        throw new HubException("A valid user identity is required.");
    }

    private async Task EnsureOtherUserExistsAsync(int userId, int otherUserId)
    {
        if (otherUserId <= 0 || otherUserId == userId
            || !await dbContext.Users.AsNoTracking().AnyAsync(user => user.Id == otherUserId && !user.IsDeleted))
            throw new HubException("The other user was not found.");
    }

    private static string GetGroupName(int firstUserId, int secondUserId)
    {
        var lowerId = Math.Min(firstUserId, secondUserId);
        var higherId = Math.Max(firstUserId, secondUserId);
        return $"chat:{lowerId.ToString(CultureInfo.InvariantCulture)}:{higherId.ToString(CultureInfo.InvariantCulture)}";
    }

    private static ChatMessageDto ToDto(DirectMessage message) => new(
        message.Id,
        message.SenderUserId,
        message.RecipientUserId,
        message.SenderName,
        message.Content,
        message.CreatedAt);
}
