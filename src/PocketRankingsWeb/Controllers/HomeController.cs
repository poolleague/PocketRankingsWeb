using Microsoft.AspNetCore.Mvc;
namespace PocketRankingsWeb.Controllers;

// Public product discovery remains available independently of Account or tournament data.
public sealed class HomeController:Controller
{
    [HttpGet("/")] public IActionResult Index()=>View();
    [HttpGet("/pricing")] public IActionResult Pricing()=>View();
    [HttpGet("/privacy")] public IActionResult Privacy()=>View();
    [HttpGet("/help")] public IActionResult Help()=>View();
    [Route("/error")]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public IActionResult Error(){Response.StatusCode=500;return View();}
}
