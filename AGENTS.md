# AGENTS.md — PocketRankingsWeb

This repository inherits the shared `PLATFORM_AGENTS.md` rules from PocketRankingsPlatform. Read `docs/CURRENT_RELEASE_HANDOFF.md` before implementation or release decisions. All work stays on a feature branch, and League remains separately owned.

Website owns public marketing, product discovery, pricing and the payment provider abstraction. It does not store or manage Account identity, credits, entitlement, subscription, competition or Player Profile state.

The 0.1.0 development phase is approved for responsive discovery, Account signup/login, a privacy-safe public ready-installation catalog, the $5.99 introductory Tournament organizer offer, and no-charge checkout with coupon entry. Actual coupon redemption, Stripe charges, entitlement grants, provisioning, DNS, persistent Production credentials and promotion require separate approval. No browser-provided origin or amount is trusted; invalid catalog responses fail closed and no-charge checkout never creates paid access.

Use the independent Docker and protected hosting contracts. Keep real secrets and customer data out of logs, source, tests, evidence and external tools. Use fictional fixtures and verified temporary probes only.
