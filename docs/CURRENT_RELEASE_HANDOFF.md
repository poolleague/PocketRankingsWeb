# Current release handoff

Working branch: `codex/dotnet10-upgrade`, stacked on the Account billing handoff candidate.
Version: 0.2.1 development candidate.

This release implements actual responsive marketing navigation, Account signup/sign-in links, Player Profile and existing League discovery, a live Tournament catalog, introductory $5.99/month plan, optional coupon entry and an explicit no-charge checkout preview. Website validates every catalog destination again at the rendering boundary and never maps user input to a backend URL. Unavailable Account causes an explicit catalog unavailable state; other public pages remain operational.

Website stores no credentials, contact data, customer records, payments or entitlement state. Account owns listing preference and the public catalog; only explicitly listed, ready, active and entitled installations with valid canonical origin appear. Billing and provisioning are separately scoped. No public DNS, Production credentials, remote deployment, verified real email or live Stripe activation has been performed.

## Verified local acceptance (2026-12-22)

- Release suite 15/15, no known vulnerable NuGet packages from configured advisory sources. Both standalone Compose manifests validated. The Production web service exposes no published host port and uses a dedicated app ingress, read-only runtime and independently encrypted key ring.
- Production-mode Website, Account, Profile and Tournament exercised using temporary TLS on loopback and separate app-only networks and databases. The actual public Profile and Tournament roots, Account signup and login, and Website discovery, search and 24 + 7 pagination worked.
- The Account additive migration preserved three existing installations with default-private catalog state. Verified authorized visibility, cross-Owner refusal, CSRF refusal, non-ready and invalid-origin/title denial, entitlement/access-disable withdrawal, public DTO minimization, and two protected database restores (Account owns the data).
- Fixed-plan preview showed $5.99/month and $0.00 due, refused malformed coupon, tampered plan and missing CSRF, and did not echo a submitted coupon. A pre-restart antiforgery state remained valid after Website restart. During Account outage, the catalog returned 503 without stale content while home, checkout and pricing remained available.
- Actual browser passed 1440x900, 390x844 and 844x390 across all six public pages, keyboard mobile navigation, catalog search and opening the Tournament site, checkout and Account Owner listing controls. No document overflow or script errors were observed.
- Integrated local read load: 100/100 responses at eight concurrent requests, median 17 ms, p95 47 ms, maximum 51 ms. Host and production capacity are not inferred from this isolated result.

Final local Website image manifest: sha256:97be3b387ac3695d80bb55f776104f9aa2bfcd7aad702d1724edc0c93605416d.

- Final mobile Lighthouse reports on home, tournament directory, pricing and checkout each scored 100 Performance, Accessibility, Best Practices and SEO. An initial generated checkout inline-style warning was removed without relaxing CSP; final Release and browser checks passed. The Windows Lighthouse launcher reported a temporary-directory cleanup error after producing some valid reports; no report runtime errors occurred.

Private Sandbox accessibility review found a label-in-name mismatch on the brand and catalog links. The corrected visible-text accessible names and regression case are included in the final 15-case candidate.

## Private remote Sandbox certification (2026-12-22/23)

Website 0.1.0 and the three separate restricted-runtime product candidates completed a real private loopback-TLS rehearsal on the existing droplet. Verified fresh Account signup/sign-in, current catalog discovery, actual Player Profile/Tournament navigation, Organizer operations, mobile registration and privacy delivery. A private Account DB outage returned a clear catalog-unavailable state while the independent Website pricing and checkout stayed operational. All 60 remote loopback catalog requests succeeded (291 ms median, 1,397 ms p95, 1,596 ms max at six concurrent requests under tight test caps). The separate tunneled client 60-request load passed with 327/545/1,279 ms median/p95/max. The first cold directory request failed closed and recovered on warm-up. Include actual catalog and Organizer authentication checks in the public activation preflight.

The final Website runtime commit fe418a8 corrected visible-text accessible names. Actual desktop and phone browser link navigation and no-charge checkout passed; repeated mobile Lighthouse home and catalog each reported 100 Performance, Accessibility, Best Practices and SEO. The populated catalog label-in-name audit passed. The Account login, Player Profile directory and Tournament public home also scored 100 across the four standard categories. All four products used separate test mounts and the private proxy had its own certificate directory, and the temporary remote Sandbox and local test resources were cleaned up. No public route was activated.

## 0.2.0 Account billing handoff

The fixed plan/no-charge preview retains the provider abstraction and offers a direct fixed link to /Account/Billing on the configured exact Account HTTPS origin. Account verifies the person, reserves the name, validates coupons, starts the isolated test provider and owns all subscriptions, refunds and provisioning. The user enters a coupon in Account billing; Website never passes the coupon as query text or persists it. Actual paid infrastructure and live provider activation remain gated.

### Local acceptance (2026-12-23/24)

- All 15 Release tests, dependency advisory scan and Production Compose/image build passed. Website no-charge preview links to the exact authenticated Account billing destination. The user re-enters any coupon in Account; Website never sends the coupon to Account in the URL.
- Actual browser handoff passed at 1440x900, 390x844 and 844x390. Final checkout Lighthouse Performance, Accessibility, Best Practices and SEO each scored 100. Account database outage produced directory 503 with independent pricing and checkout still available; recovery restored directory and authenticated Account billing.
- Final local Website image ID: `sha256:bb8ccee3d73df49a1e279f18f9a0f7074eeeb63adabcd29fb0be0f2dddcfed13`. This candidate is local only. Actual provider test-account acceptance, remote certification and public deployment are pending.

## 0.2.1 .NET 10 LTS runtime upgrade

- Release tests 15/15 passed on SDK 10.0.405. NuGet audit found no known vulnerable packages from configured sources. Both Compose manifests and the exact official Linux image build were validated. Final ASP.NET Core and .NET runtimes: 10.0.16; non-root UID 1654.
- Replaced obsolete proxy-network and password-protected PKCS#12 loading APIs. The isolated public proxy accepted valid TLS requests; an untrusted peer supplying spoofed HTTPS forwarding received a 307 redirect. Public internal-path requests were refused, and authenticated mutation with missing CSRF was rejected.
- The existing no-charge checkout form and its encrypted antiforgery state remained valid after migration, including the fixed Account billing handoff. Website has no database.
- All four products passed 1440x900, 390x844 and 844x390 browser workflow checks. The bounded fictional Website catalog read test completed 60/60 at concurrency six (12.7 ms median, 28.1 ms p95, 29.6 ms maximum). Account database outage returned readiness/catalog 503 while independent Website pricing, Profile and Tournament remained available; restarting the database restored catalog access.
- Final local image ID: `sha256:c2605089b8bdac9f7347e9a393f2cd2846f986ce57a32e295fe704a0e8a66258`. This upgrade has local Production-mode acceptance only. Actual remote certification and public promotion require approval of the changed candidate.

The authenticated billing handoff and no-charge preview remained available on .NET 10. See the Platform readiness roadmap for the consolidated current audit evidence.
