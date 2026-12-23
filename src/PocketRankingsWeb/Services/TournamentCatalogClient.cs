using Microsoft.AspNetCore.WebUtilities;
using System.Text.Json;
using PocketRankingsWeb.Models;
namespace PocketRankingsWeb.Services;

// Bounded live reads prevent stale listings from surviving an Account outage or a withdrawn installation.
public sealed class TournamentCatalogClient(SiteOptions options,IHttpClientFactory clients)
{
    private static readonly JsonSerializerOptions JsonOptions=new(JsonSerializerDefaults.Web){MaxDepth=8};

    public async Task<TournamentCatalogPage?> GetAsync(string search,string after,CancellationToken cancellationToken)
    {
        if(!SiteOptions.ValidSearch(search)||(after.Length>0&&!SiteOptions.ValidSlug(after)))return null;
        var parameters=new Dictionary<string,string?>();
        if(search.Length>0)parameters["q"]=search;
        if(after.Length>0)parameters["after"]=after;
        var address=QueryHelpers.AddQueryString(options.AccountCatalogUrl,parameters);
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(4));
        try
        {
            using var client=clients.CreateClient("TournamentCatalog");
            using var request=new HttpRequestMessage(HttpMethod.Get,address);
            using var response=await client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,deadline.Token);
            if(!response.IsSuccessStatusCode)return null;
            await using var stream=await response.Content.ReadAsStreamAsync(deadline.Token);
            var buffer=new byte[65537];var count=0;
            while(count<buffer.Length)
            {
                var read=await stream.ReadAsync(buffer.AsMemory(count),deadline.Token);
                if(read==0)break;
                count+=read;
            }
            if(count==0||count>65536)return null;
            var page=JsonSerializer.Deserialize<TournamentCatalogPage>(buffer.AsSpan(0,count),JsonOptions);
            if(page?.Entries is null||page.Entries.Count>SiteOptions.CatalogPageSize)return null;
            var prior=after;
            foreach(var item in page.Entries)
            {
                if(item is null||!SiteOptions.ValidName(item.DisplayName)||!options.ValidTournamentUrl(item.Slug,item.Url)||
                    string.CompareOrdinal(item.Slug,prior)<=0)return null;
                prior=item.Slug;
            }
            if(page.NextCursor is not null&&(!SiteOptions.ValidSlug(page.NextCursor)||string.CompareOrdinal(page.NextCursor,prior)<0||string.CompareOrdinal(page.NextCursor,after)<=0))return null;
            return page;
        }
        catch(Exception exception) when(exception is HttpRequestException or JsonException or IOException or OperationCanceledException)
        {return null;}
    }
}
