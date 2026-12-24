# Pocket Rankings — Website

Runtime and test projects target .NET 10 LTS. The repository pins the .NET 10 SDK feature line in `global.json`; the official .NET 10 container can build the product without a host SDK installation.

Independent public front door for Pocket Rankings. Visitors can discover Tournament installations explicitly listed by their Owners, browse to Player Profile, visit the existing Blair 8 Ball League, or create/sign in to an Account. The Website owns no player credentials, entitlement, competition data or payment records.

The Tournament organizer introductory offer is $5.99 per month. Checkout is an explicit no-charge preview behind `IPaymentProvider`, with optional coupon entry; coupon redemption, subscription activation and installation provisioning remain separate approved phases.

## Run locally

From the repository root, run `dotnet run --project src/PocketRankingsWeb` or `docker compose up --build` for a loopback-only Development instance. Default product origins are the proposed Pocket Rankings public names; the catalog displays an unavailable state until its configured Account endpoint is reachable.

Production hosting uses a protected mounted encrypted antiforgery key ring, exact trusted proxy and hostname allowlist, non-root immutable Website image, dedicated app-only ingress and no published app port. There is no Website database because this phase persists no customer or entitlement state. See [hosting](docs/PRODUCTION_HOSTING.md), [testing](docs/TESTING.md) and [release handoff](docs/CURRENT_RELEASE_HANDOFF.md).

The original coming-soon page remains in Git history. The generated billiards photograph is an original decorative asset, optimized locally as WebP with no external fonts or image requests.

Website 0.2.0 offers a fixed Account billing link after the $5.99 preview. The Account service manages test checkout, coupon validation and subscription ownership; Website remains independent and stores no billing data.
