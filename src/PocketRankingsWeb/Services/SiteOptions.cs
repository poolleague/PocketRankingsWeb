using System.Text.RegularExpressions;
namespace PocketRankingsWeb.Services;

// Configuration is the only source of product links. User input can never become an arbitrary redirect or server-side URL.
public sealed class SiteOptions
{
    public string AccountOrigin {get;}
    public string PlayerProfileOrigin {get;}
    public string LeagueOrigin {get;}
    public string AccountCatalogUrl {get;}
    public string TournamentDomain {get;}
    public int TournamentPort {get;}
    public const int CatalogPageSize=24;

    public SiteOptions(IConfiguration configuration)
    {
        AccountOrigin=RequireOrigin(configuration["ProductLinks:AccountOrigin"]);
        PlayerProfileOrigin=RequireOrigin(configuration["ProductLinks:PlayerProfileOrigin"]);
        LeagueOrigin=RequireOrigin(configuration["ProductLinks:LeagueOrigin"]);
        var endpoint=configuration["TournamentCatalog:AccountApiUrl"];
        if(!Uri.TryCreate(endpoint,UriKind.Absolute,out var uri)||uri.Scheme!=Uri.UriSchemeHttps||
            uri.AbsolutePath!="/public/tournament-catalog"||uri.UserInfo!=""||uri.Query!=""||uri.Fragment!="")
            throw new InvalidOperationException("TournamentCatalog:AccountApiUrl must be the fixed HTTPS Account catalog endpoint.");
        AccountCatalogUrl=uri.AbsoluteUri;
        TournamentDomain=(configuration["TournamentCatalog:PublicDomain"]??"").Trim().ToLowerInvariant();
        TournamentPort=configuration.GetValue("TournamentCatalog:PublicPort",443);
        if(Uri.CheckHostName(TournamentDomain)!=UriHostNameType.Dns||!TournamentDomain.Contains('.')||TournamentDomain.EndsWith('.')||TournamentPort is <1 or >65535)
            throw new InvalidOperationException("Tournament catalog requires an exact public Tournament DNS domain and HTTPS port.");
    }

    private static string RequireOrigin(string? value)
    {
        if(!Uri.TryCreate(value,UriKind.Absolute,out var uri)||uri.Scheme!=Uri.UriSchemeHttps||uri.AbsolutePath!="/"||
            uri.UserInfo!=""||uri.Query!=""||uri.Fragment!=""||Uri.CheckHostName(uri.Host)!=UriHostNameType.Dns)
            throw new InvalidOperationException("ProductLinks must contain exact HTTPS product origins.");
        return uri.GetLeftPart(UriPartial.Authority);
    }

    public string AccountLogin=>AccountOrigin+"/Account/Login";
    public string AccountSignup=>AccountOrigin+"/Account/Signup";
    public string AccountPrivacy=>AccountOrigin+"/Account/Privacy";
    public string AccountEmail=>AccountOrigin+"/Account/Email";
    public string AccountRecovery=>AccountOrigin+"/Account/ForgotPassword";
    public string AccountTournaments=>AccountOrigin+"/Account/Tournaments";
    public string AccountBilling=>AccountOrigin+"/Account/Billing";
    public string PlayerDirectory=>PlayerProfileOrigin+"/players";
    public static bool ValidSlug(string? slug)=>slug is not null&&Regex.IsMatch(slug,"^[a-z0-9][a-z0-9-]{1,38}[a-z0-9]$",RegexOptions.CultureInvariant);
    public static bool ValidName(string? name)=>name is not null&&name.Trim().Length is >=2 and <=100&&!name.Any(char.IsControl)&&!name.Contains('<')&&!name.Contains('>');
    public static bool ValidSearch(string? search)=>search is null||(search.Length<=80&&!search.Any(char.IsControl));

    // Independently validates Account output before rendering any link.
    public bool ValidTournamentUrl(string slug,string? value)
    {
        if(!ValidSlug(slug)||!Uri.TryCreate(value,UriKind.Absolute,out var url))return false;
        var expected=$"https://{slug}.{TournamentDomain}"+(TournamentPort==443?"":$":{TournamentPort}");
        return url.Scheme==Uri.UriSchemeHttps&&url.Host==$"{slug}.{TournamentDomain}"&&url.Port==TournamentPort&&
            url.AbsolutePath=="/"&&url.Query==""&&url.Fragment==""&&url.UserInfo==""&&
            (value==expected||value==expected+"/");
    }
}
