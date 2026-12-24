using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PocketRankingsWeb.Models;
using PocketRankingsWeb.Services;

namespace PocketRankingsWeb.Tests;

public sealed class WebsiteTests
{
    [Theory]
    [InlineData("https://room-one.tournament.example.test",true)]
    [InlineData("https://room-one.tournament.example.test/",true)]
    [InlineData("http://room-one.tournament.example.test",false)]
    [InlineData("https://room-one.tournament.example.test.evil.test",false)]
    [InlineData("https://room-two.tournament.example.test",false)]
    [InlineData("https://room-one.tournament.example.test/private",false)]
    [InlineData("https://room-one.tournament.example.test/?token=x",false)]
    public void CatalogLinkMustMatchExactInstallationOrigin(string url,bool expected)=>Assert.Equal(expected,Options().ValidTournamentUrl("room-one",url));

    [Fact]
    public async Task CheckoutPreviewCannotChargeOrGrantAccess()
    {
        var provider=new NoChargePaymentProvider();
        var quote=await provider.PreviewAsync(TournamentPlan.Code,"FIXTURE",default);
        Assert.Equal(5.99m,quote.IntroMonthlyPrice);
        Assert.Equal(0m,quote.DueToday);
        Assert.True(quote.CouponEntered);
        Assert.False(quote.PaymentActive);
        await Assert.ThrowsAsync<ArgumentException>(()=>provider.PreviewAsync("other","",default));
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.Redirect)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task FailedUpstreamNeverReturnsCachedListings(HttpStatusCode status)
    {
        var client=new TournamentCatalogClient(Options(),new FakeFactory(status,"{}"));
        Assert.Null(await client.GetAsync("","",default));
    }

    [Fact]
    public async Task AcceptsExactCatalogAndFailsClosedOnUnsafeOrDuplicateEntries()
    {
        var options=Options();
        var good=new TournamentCatalogEntry("room-one","Fictional Room","https://room-one.tournament.example.test");
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
        string Encode(params TournamentCatalogEntry[] entries)=>JsonSerializer.Serialize(new TournamentCatalogPage(entries,null),json);
        var available=new TournamentCatalogClient(options,new FakeFactory(HttpStatusCode.OK,Encode(good)));
        Assert.Single((await available.GetAsync("","",default))!.Entries);
        var unsafeClient=new TournamentCatalogClient(options,new FakeFactory(HttpStatusCode.OK,Encode(good with {Url="https://evil.example.test"})));
        Assert.Null(await unsafeClient.GetAsync("","",default));
        var duplicate=new TournamentCatalogClient(options,new FakeFactory(HttpStatusCode.OK,Encode(good,good)));
        Assert.Null(await duplicate.GetAsync("","",default));
    }

    [Fact]
    public async Task OversizedAndInvalidCursorResponsesFailClosed()
    {
        var client=new TournamentCatalogClient(Options(),new FakeFactory(HttpStatusCode.OK,new string('x',65537)));
        Assert.Null(await client.GetAsync("","",default));
        Assert.Null(await client.GetAsync("","https://evil.example.test",default));
    }

    [Fact]
    public void ConfiguredProductLinksAreFixed()
    {
        Assert.Equal("https://account.example.test/Account/Signup",Options().AccountSignup);
        Assert.Equal("https://account.example.test/Account/Billing",Options().AccountBilling);
        Assert.Equal("https://player.example.test/players",Options().PlayerDirectory);
        Assert.Throws<InvalidOperationException>(()=>Options("http://account.example.test"));
    }

    [Fact]
    public void CatalogAccessibleNamesIncludeVisibleLinkText()
    {
        var repository = new DirectoryInfo(AppContext.BaseDirectory);
        while (repository is not null && !File.Exists(Path.Combine(repository.FullName,"PocketRankingsWeb.sln")))
            repository = repository.Parent;
        Assert.NotNull(repository);
        var views = Path.Combine(repository!.FullName,"src","PocketRankingsWeb","Views");
        var layout = File.ReadAllText(Path.Combine(views,"Shared","_Layout.cshtml"));
        var catalog = File.ReadAllText(Path.Combine(views,"Tournaments","Index.cshtml"));
        Assert.Contains("<a class=\"brand\" href=\"/\">",layout);
        Assert.Contains("aria-label=\"Open tournament site for @item.DisplayName\">Open tournament site",catalog);
    }
    private static SiteOptions Options(string account="https://account.example.test")
    {
        var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["ProductLinks:AccountOrigin"]=account,["ProductLinks:PlayerProfileOrigin"]="https://player.example.test",
            ["ProductLinks:LeagueOrigin"]="https://league.example.test",
            ["TournamentCatalog:AccountApiUrl"]="https://account.example.test/public/tournament-catalog",
            ["TournamentCatalog:PublicDomain"]="tournament.example.test"
        }).Build();
        return new(config);
    }

    private sealed class FakeFactory(HttpStatusCode status,string body):IHttpClientFactory
    {
        public HttpClient CreateClient(string name)=>new(new FakeHandler(status,body));
        private sealed class FakeHandler(HttpStatusCode status,string body):HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
            {
                Assert.Equal("account.example.test",request.RequestUri!.Host);
                return Task.FromResult(new HttpResponseMessage(status){Content=new StringContent(body)});
            }
        }
    }
}
