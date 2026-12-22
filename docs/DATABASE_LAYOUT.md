# Website database boundary

Website 0.1.0 persists no user, contact, order, coupon redemption, entitlement or competition data and has no database, schema or migration. Account owns the authoritative catalog fields and access state. Website retrieves only the public catalog DTO and uses an independent encrypted Data Protection key directory for antiforgery protection. Never query or share an Account database connection.
