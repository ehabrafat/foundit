using Application.Posts;
using Microsoft.AspNetCore.Mvc;

namespace FounditAi.Controllers;

[ApiController]
[Route("api/matches")]
public sealed class MatchesController(IPostService postService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PostMatchDto>>> GetMatches(CancellationToken cancellationToken) =>
        Ok(await postService.GetMatchesAsync(cancellationToken));
}
