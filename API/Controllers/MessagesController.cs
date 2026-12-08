using System.Security.Claims;
using FounditAi.Contracts;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FounditAi.Controllers;

[ApiController]
[Authorize]
[Route("api/messages")]
public sealed class MessagesController(ApiDbContext dbContext) : ControllerBase
{
    [HttpGet("{otherUserId:int}")]
    public async Task<ActionResult<PagedChatMessagesResponse>> GetMessages(
        int otherUserId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        if (otherUserId <= 0 || otherUserId == userId)
            return BadRequest(new { message = "Provide another valid user ID." });

        if (page < 1 || pageSize is < 1 or > 100)
            return BadRequest(new { message = "Page must be at least 1 and pageSize must be between 1 and 100." });

        var otherUserExists = await dbContext.Users.AsNoTracking()
            .AnyAsync(user => user.Id == otherUserId && !user.IsDeleted, cancellationToken);
        if (!otherUserExists)
            return NotFound();

        var conversation = dbContext.DirectMessages.AsNoTracking()
            .Where(message => !message.IsDeleted
                && ((message.SenderUserId == userId && message.RecipientUserId == otherUserId)
                    || (message.SenderUserId == otherUserId && message.RecipientUserId == userId)));

        var totalCount = await conversation.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var messages = Array.Empty<ChatMessageDto>();

        if (page <= totalPages)
        {
            var skip = (page - 1) * pageSize;
            var pageMessages = await conversation
                .OrderByDescending(message => message.CreatedAt)
                .ThenByDescending(message => message.Id)
                .Skip(skip)
                .Take(pageSize)
                .Select(message => new ChatMessageDto(
                    message.Id,
                    message.SenderUserId,
                    message.RecipientUserId,
                    message.SenderName,
                    message.Content,
                    message.CreatedAt))
                .ToListAsync(cancellationToken);

            pageMessages.Reverse();
            messages = pageMessages.ToArray();
        }

        return Ok(new PagedChatMessagesResponse(
            messages,
            page,
            pageSize,
            totalCount,
            totalPages,
            page < totalPages,
            page > 1 && page <= totalPages));
    }
}
