using Microsoft.AspNetCore.Mvc;
using PocketRankingsWeb.Models;
using PocketRankingsWeb.Services;
namespace PocketRankingsWeb.Controllers;

// Only current validated catalog entries are rendered; an upstream failure is an explicit unavailable state.
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class TournamentsController(TournamentCatalogClient catalog):Controller
{
    [HttpGet("/tournaments")]
    public async Task<IActionResult> Index(string? q,string? after,CancellationToken cancellationToken)
    {
        q=q?.Trim()??"";after=after??"";
        if(!SiteOptions.ValidSearch(q)||(after.Length>0&&!SiteOptions.ValidSlug(after)))
        {
            Response.StatusCode=400;
            return View(new TournamentDirectoryViewModel([],"",null,true,"Enter a search of up to 80 characters or return to the directory."));
        }
        var page=await catalog.GetAsync(q,after,cancellationToken);
        if(page is null){Response.StatusCode=503;return View(new TournamentDirectoryViewModel([],q,null,false,null));}
        return View(new TournamentDirectoryViewModel(page.Entries,q,page.NextCursor,true,null));
    }
}
