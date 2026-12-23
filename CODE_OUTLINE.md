# Website code outline

- `Controllers/HomeController.cs`, `Views/Home/` — landing, pricing, privacy and help.
- `Controllers/TournamentsController.cs`, `Services/TournamentCatalogClient.cs`, `Views/Tournaments/` — bounded live Account catalog and public search.
- `Controllers/CheckoutController.cs`, `Services/PaymentProvider.cs`, `Views/Checkout/` — fixed server-side introductory plan and no-charge preview.
- `Services/SiteOptions.cs` — exact product links, origin and catalog validation.
- `Program.cs`, `Services/ProductionHostingSecurity.cs` — application middleware, protected antiforgery, trusted forwarding and readiness.
- `wwwroot/css/site.css`, `wwwroot/images/pool-hall.webp` and `Views/Shared/_Layout.cshtml` — responsive Website shell and original imagery.
- `docker-compose.production.yml`, `production.env.example`, `Dockerfile` — independent immutable deployment contract.
