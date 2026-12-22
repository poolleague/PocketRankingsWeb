using Microsoft.AspNetCore.Mvc;
using PocketRankingsWeb.Models;
using PocketRankingsWeb.Services;
namespace PocketRankingsWeb.Controllers;

// No personal details or payment instruments are collected by the preview checkout.
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class CheckoutController(IPaymentProvider provider):Controller
{
    [HttpGet("/checkout")] public IActionResult Index()=>View(new CheckoutInput());

    [HttpPost("/checkout")]
    [RequestSizeLimit(8192)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Preview(CheckoutInput input,CancellationToken cancellationToken)
    {
        if(input.Plan!=TournamentPlan.Code)ModelState.AddModelError(nameof(input.Plan),"Choose the Tournament organizer introductory plan.");
        if(!ModelState.IsValid)
        {
            // Never echo a submitted coupon or arbitrary plan key into the returned form.
            var message=input.Plan!=TournamentPlan.Code?"Choose the Tournament organizer introductory plan.":"Enter a valid coupon code.";
            ModelState.Clear();
            ModelState.AddModelError("",message);
            Response.StatusCode=400;
            return View("Index",new CheckoutInput());
        }
        var preview=await provider.PreviewAsync(input.Plan,input.Coupon,cancellationToken);
        return View(preview);
    }
}
