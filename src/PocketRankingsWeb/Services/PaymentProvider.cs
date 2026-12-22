using PocketRankingsWeb.Models;
namespace PocketRankingsWeb.Services;

// A future provider can implement the checkout contract without moving entitlement state into Website.
public interface IPaymentProvider
{
    Task<CheckoutPreview> PreviewAsync(string plan,string? coupon,CancellationToken cancellationToken);
}

// Produces an explicit no-charge preview, without recording coupon redemption or purchased access.
public sealed class NoChargePaymentProvider:IPaymentProvider
{
    public Task<CheckoutPreview> PreviewAsync(string plan,string? coupon,CancellationToken cancellationToken)
    {
        if(plan!=TournamentPlan.Code)throw new ArgumentException("Unsupported plan.",nameof(plan));
        return Task.FromResult(new CheckoutPreview(0m,TournamentPlan.MonthlyPrice,!string.IsNullOrWhiteSpace(coupon),false));
    }
}
