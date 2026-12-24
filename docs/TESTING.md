# Website validation

Run `dotnet test -c Release`, dependency advisory scan and both Docker Compose manifest checks. The initial suite covers public origin and config validation, provider-neutral fixed introductory quote and no-charge preview, catalog response validation, invalid cursor, oversized response, duplicate/unsafe entries and upstream failures.

Local Production-mode acceptance also exercises actual Account listing consent, public opt-in visibility, unauthorized owner and lifecycle/entitlement denial, search, pagination, exact product links, Account outage recovery, antiforgery and price/coupon tamper, encrypted key recreation, browser keyboard/mobile/desktop navigation, Lighthouse and bounded catalog read load. Use fictional installations and temporary TLS only.

Website does not own a database, so test Account additive listing migration and protected backup/restore in its separate isolated PostgreSQL stack. No public routing, real payment or provider activation follows from these tests.

The final 0.1.0 candidate adds a label-in-name regression case for the brand and catalog links (15 Release tests total). In actual browser audits, verify the visible link wording is included in the accessible name, including catalog results populated with fictional listing data.

0.2.0 checks the fixed /Account/Billing destination and no-charge preview. Integrated browser coverage enters the Account-owned test billing flow without placing a coupon or payment reference in the Website link.

Version 0.2.1 targets `net10.0` in application and test projects and validates the pinned .NET 10 SDK, supported hosting-security APIs, Linux .NET 10 container, previous-candidate upgrade, encrypted session/antiforgery continuity, proxy spoofing, availability, responsive browser and protected recovery checks. Preserve the complete 15-case Release inventory.
