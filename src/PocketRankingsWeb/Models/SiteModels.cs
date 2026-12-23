using System.ComponentModel.DataAnnotations;
namespace PocketRankingsWeb.Models;

public sealed record TournamentCatalogEntry(string Slug,string DisplayName,string Url);
public sealed record TournamentCatalogPage(IReadOnlyList<TournamentCatalogEntry> Entries,string? NextCursor);
public sealed record TournamentDirectoryViewModel(IReadOnlyList<TournamentCatalogEntry> Entries,string Search,string? NextCursor,bool Available,string? Error);

// Plan identity and pricing are owned by the server, never accepted from a browser-hidden amount.
public static class TournamentPlan
{
    public const string Code="tournament_intro";
    public const decimal MonthlyPrice=5.99m;
    public static string PriceLabel=>MonthlyPrice.ToString("$0.00",System.Globalization.CultureInfo.InvariantCulture);
}
public sealed class CheckoutInput
{
    [Required] public string Plan {get;set;}=TournamentPlan.Code;
    [StringLength(32)]
    [RegularExpression("^[A-Za-z0-9_-]*$",ErrorMessage="Enter up to 32 letters, numbers, dashes or underscores.")]
    public string? Coupon {get;set;}
}
public sealed record CheckoutPreview(decimal DueToday,decimal IntroMonthlyPrice,bool CouponEntered,bool PaymentActive);
