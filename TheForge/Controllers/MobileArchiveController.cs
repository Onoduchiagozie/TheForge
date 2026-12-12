using Microsoft.AspNetCore.Mvc;
using TheForge.Services.SceneArchive;
using TheForge.Services.SceneArchive.Dtos;

namespace TheForge.Controllers;

[ApiController]
[Route("api/archive")]
public sealed class MobileArchiveController(ISceneArchiveService archive) : ControllerBase
{
    private static object Card(SceneCardSummary card) => new {
        id = card.Id, title = card.Title, book = card.BookTitle,
        teaser = card.Teaser, kind = card.SceneType
    };

    [HttpGet("rows")]
    public async Task<IActionResult> Rows(CancellationToken ct)
    {
        var rows = await archive.GetLandingRowsAsync(ct);
        return Ok(rows.Select(row => new { label = row.DisplayLabel, cards = row.Cards.Select(Card) }));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length > 500) return BadRequest();
        return Ok((await archive.SearchScenesAsync(q.Trim(), ct)).Select(Card));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var scene = await archive.GetSceneDetailAsync(id, ct);
        if (scene is null) return NotFound();
        return Ok(new { chronicle = scene.Chronicle, prompt = scene.QueryPrompt });
    }
}
