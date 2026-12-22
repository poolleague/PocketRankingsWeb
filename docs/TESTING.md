# Website validation

Run `dotnet test -c Release`, dependency advisory scan and both Docker Compose manifest checks. The initial suite covers public origin and config validation, provider-neutral fixed introductory quote and no-charge preview, catalog response validation, invalid cursor, oversized response, duplicate/unsafe entries and upstream failures.

Local Production-mode acceptance also exercises actual Account listing consent, public opt-in visibility, unauthorized owner and lifecycle/entitlement denial, search, pagination, exact product links, Account outage recovery, antiforgery and price/coupon tamper, encrypted key recreation, browser keyboard/mobile/desktop navigation, Lighthouse and bounded catalog read load. Use fictional installations and temporary TLS only.

Website does not own a database, so test Account additive listing migration and protected backup/restore in its separate isolated PostgreSQL stack. No public routing, real payment or provider activation follows from these tests.
