using Microsoft.AspNetCore.Mvc;
using PocketRankingsWeb.Services;

var builder=WebApplication.CreateBuilder(args);
ProductionHostingSecurity.AddSecretFiles(builder.Configuration);
using var hostingSecurity=ProductionHostingSecurity.Configure(builder,"pocketrankings-web");
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics",LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http.HttpClient.TournamentCatalog",LogLevel.Warning);
builder.Services.AddControllersWithViews(options=>options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAntiforgery(options=>
{
    options.Cookie.Name=builder.Environment.IsDevelopment()?"PocketRankingsWeb.Development.CSRF":"__Host-PocketRankingsWeb-CSRF";
    options.Cookie.HttpOnly=true;
    options.Cookie.SameSite=SameSiteMode.Strict;
    options.Cookie.SecurePolicy=builder.Environment.IsDevelopment()?CookieSecurePolicy.SameAsRequest:CookieSecurePolicy.Always;
});
builder.Services.AddSingleton<SiteOptions>();
builder.Services.AddSingleton<TournamentCatalogClient>();
builder.Services.AddSingleton<IPaymentProvider,NoChargePaymentProvider>();
builder.Services.AddHttpClient("TournamentCatalog",client=>client.Timeout=TimeSpan.FromSeconds(4))
    .ConfigurePrimaryHttpMessageHandler(()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false});

var app=builder.Build();
_ = app.Services.GetRequiredService<SiteOptions>();
if(hostingSecurity is not null)ProductionHostingSecurity.VerifyKeyRing(app.Services);
app.UseForwardedHeaders();
if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
// Website accepts no credentials or card data. Forms stay same-origin, and product navigation uses fixed HTTPS links.
app.Use(async (context,next)=>
{
    context.Response.Headers["X-Content-Type-Options"]="nosniff";
    context.Response.Headers["X-Frame-Options"]="DENY";
    context.Response.Headers["Referrer-Policy"]="no-referrer";
    context.Response.Headers["Content-Security-Policy"]="default-src 'self'; img-src 'self' data:; style-src 'self'; script-src 'self'; object-src 'none'; form-action 'self'; frame-ancestors 'none'; base-uri 'self'";
    context.Response.Headers["Permissions-Policy"]="camera=(), microphone=(), geolocation=()";
    await next();
});
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
// Website readiness is local. Account outages degrade discovery while public pricing remains available.
app.MapGet("/health/live",()=>Results.Json(new{status="healthy",product="web"}));
app.MapGet("/health/ready",()=>Results.Json(new{status="healthy",product="web"}));
app.MapGet("/health",()=>Results.Json(new{status="healthy",product="web"}));
app.Run();
