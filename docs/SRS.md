# Sofra — Software Requirements Specification (SRS)

**Version:** 1.0 — 2026-11-29. Describes the system **as implemented** today; where the PRD states intent, this document states actual behavior with enough precision to verify it.
**Related documents:** [PRD](PRD.md) (product goals, features, business rules) · [backend-architecture](backend-architecture.md) · [frontend-architecture](frontend-architecture.md) · [erd](erd.md) (database model) · [API](API.md) (endpoint reference)

## 1. Introduction

**Purpose.** This document specifies what the Sofra system does today: its users, its behaviors, its interfaces with the outside world, its data, its quality requirements, and its constraints. It is the system-level counterpart to the PRD — the PRD explains *why and what for*, this document specifies *what the software actually does and how that is verified*.

**Scope.** Sofra is a multi-vendor restaurant marketplace: customers discover restaurants and order food; restaurant owners run storefronts, menus, and incoming orders; administrators curate the marketplace. The system covers accounts with verified emails and one-time-code recovery, public discovery, restaurant onboarding through admin-reviewed applications, per-restaurant menus, a single-restaurant cart, checkout with a live charges preview, an order lifecycle with full status history and cancellation, payment records with a transaction ledger, and administrative oversight. Out of scope today: online payment capture through a real gateway, courier integration, notifications beyond transactional email, reviews, and loyalty features (see PRD §13, Open Decisions).

**Intended audience.** Developers maintaining or extending the system, reviewers assessing it, and anyone writing acceptance tests against it.

**How to read it.** Sections 2–4 describe the system and its behavior; sections 5–9 fix quality, data, rules, constraints, and verification. Requirement identifiers from the PRD (`FR-xx`, `NFR-xx`) are reused here so the two documents stay traceable to each other. Business rules cited as `BR-xx` are defined in the PRD (§7) and enforced in the domain model.

**Definitions.** *Storefront* — an approved restaurant as seen by customers. *Menu type* — a restaurant's own sub-category under a platform food category. *OTP* — a one-time 6-digit code sent by email (two purposes: verify email, reset password). *Price snapshot* — the per-line prices frozen at order time (BR-04). *Projection* — a response materialized inside a SQL query instead of loading entities into memory.

## 2. Overall Description

**Product perspective.** One platform, three audiences, one database. Every storefront is born from an application that an administrator approves (BR-01); nothing is orderable that isn't approved, available, and accepting orders (BR-05, BR-09). Orders belong to exactly one restaurant (BR-02) and preserve their purchase-time prices forever (BR-04).

**User classes.**

| User | Capabilities | Gate |
|---|---|---|
| Guest (unauthenticated) | Browse approved restaurants, view menus and food categories, register, verify email, recover password | none |
| Customer | Everything a guest sees plus cart, checkout, order placement, order tracking, cancellation, order history, applications to open a restaurant, profile (phone number) | valid session + `Customer` role |
| Restaurant owner | Customer capabilities plus manage own restaurant and menu, upload images, toggle accepting-orders, process incoming orders, owner dashboard | valid session + `Restaurant` role; ownership resolved per request (BR-03) |
| Administrator | Full platform oversight: application review, restaurant suspension, account management incl. locking, all orders, payments, platform categories, dashboard | valid session + `Administrator` role |

**Operating environment.** Backend: .NET 10 Web API (`/api/v1`, clean architecture — Domain, Application, Infrastructure, Api). Persistence: SQL Server via EF Core (enum columns as strings, migrations applied at startup). Background work: Hangfire on the same database. Frontend: React 19 + TypeScript SPA (Vite dev server proxies `/api` to the API). External services: Gmail SMTP (transactional email) and Cloudinary (image storage) — both configured through **user secrets**, never committed (appsettings.json carries labeled placeholders). The API serves no HTML; the SPA is the only client.

**Assumptions and dependencies.** One admin account is seeded at startup from configuration. Sign-in requires a verified email, so email delivery must work for onboarding to complete. Online payment is recorded per order but no gateway is integrated (records only, no money capture). Orders are placed by authenticated customers — there is no guest checkout.

## 3. Functional Requirements by Subsystem

### 3.1 Accounts and authentication (PRD FR-01…FR-05)

- **Registration.** `POST /auth/register` accepts email + password and returns **204 with no session**. A 6-digit verification code is emailed through the background job queue; the account stays `EmailConfirmed = false` until the code is consumed.
- **Email verification.** `POST /auth/verify-email {email, otp}` consumes the code (hash-compared, single-use, expiring) and sets the confirmed flag. Codes are hashed at rest — only the newest code works; requesting a fresh one marks all active codes used.
- **Resend.** `POST /auth/resend-verification {email}` emails a new code and always answers 204 — for unknown *or* already-verified addresses alike (anti-enumeration).
- **Sign-in.** `POST /auth/login` blocks unverified addresses with "Please verify your email address before signing in." Verified sign-in issues a 15-minute access JWT plus a single-use 7-day refresh token.
- **Session.** `POST /auth/refresh` rotates the pair (old refresh token is single-use); `POST /auth/logout` revokes it. `GET/PUT /auth/me` reads and updates the profile — the updatable field today is the phone number.
- **Recovery.** `POST /auth/forgot-password` emails a reset code (always 204, same anti-enumeration); `POST /auth/reset-password {email, otp, newPassword}` consumes it and sets the new password.
- **Lockout.** Administrators can lock an account; Identity's lockout enforcement then rejects sign-ins.

### 3.2 Discovery and menus (PRD FR-06…FR-10, FR-13…FR-16)

- Public discovery lists **approved** restaurants only, filterable by food category and searchable by name, paged server-side. Details show address, phone, description, cover image, and an *Accepting orders* flag; the public menu shows available items grouped by the restaurant's own menu types, with prices, descriptions, and images.
- Owners manage their own menu types and items through `/restaurants/me/menu`: CRUD for types (delete blocked unless empty) and items, availability toggles, and image upload/removal per restaurant and per item. Item deletion is **blocked when historical orders reference the item** — mark it unavailable instead (price snapshot protection, BR-04).
- Platform food categories (Burger, Pizza, …) are managed by administrators and visible publicly.

### 3.3 Restaurant onboarding and storefront (PRD FR-11, FR-12, FR-17, FR-18, FR-47…FR-49)

- A customer submits an application (`POST /restaurants/apply`) with name, address, phone, and description — one pending application at a time. Applications are tracked at `/restaurants/my-applications`.
- An administrator approves (which creates the `Restaurant`, links the owner, and grants the `Restaurant` role) or rejects with a reason. Suspension hides a restaurant from discovery and blocks new orders (BR-09) without deleting anything; reinstatement restores it.
- An approved owner manages exactly one storefront: `GET/PUT/PATCH /restaurants/me`, image upload/removal, and the accepting-orders toggle. Every owner handler resolves the restaurant from the caller's identity — a non-owner's request is a clean 404 (BR-03).

### 3.4 Cart (PRD FR-19…FR-24)

- One cart per customer, holding items from **one restaurant** — the first added item binds the cart; an item from a different restaurant is rejected (409) until the cart is cleared. Quantity updates and per-item removal are supported; the cart response carries the restaurant, per-line prices, quantities, line totals, and the subtotal.
- Adding or ordering an unavailable item is rejected (BR-05). Prices shown are current menu prices; the purchase-time snapshot only happens at order placement.

### 3.5 Checkout and order placement (PRD FR-25…FR-31)

- `POST /orders/preview` computes the exact charges for the current cart and fulfilment choice — subtotal, tax (14%), delivery fee (15 for delivery, 0 for pickup), total — from the same pricing service used at placement (BR-11). Delivery requires a typed address; the checkout UI requests a preview only when one is possible.
- `POST /orders` validates in one unit of work: the cart is non-empty and single-restaurant, the restaurant is approved and accepting orders, and every item is still available (BR-05). The order snapshots line items (name, unit price, quantity) and totals; a `Pending` payment record is created; the cart is cleared; and the order's status history opens with its initial `Pending` entry. The buyer receives the full order with its id and totals.
- Scheduled-for-later orders and tip/discount entry do not exist today (discount is a supported domain field, always 0 from the UI).

### 3.6 Order processing, tracking, and cancellation (PRD FR-32…FR-42)

- The lifecycle is a domain-enforced state machine: **Pending → Accepted → Preparing → Ready → Completed**, with **Rejected** and **Cancelled** as terminal outcomes (BR-06, BR-08). Only the owning restaurant (or an administrator) moves status; customers see their own orders only (BR-10).
- Every transition — and the initial placement — writes an immutable `OrderStatusHistory` row (who, to what status, why, when), reconstructable from the order details response.
- Delivery orders carry an independent `DeliveryStatus`: `Pending` at placement, `Collected` when ready, `Delivered` on completion; cancellation stops quoting delivery progress in the UI.
- Customers cancel **Pending** orders with a reason in one confirmable action; after acceptance, cancellation follows the restaurant's policy (exact policy still an open decision — PRD §13). Cancelled and rejected orders are permanent.
- `POST /restaurants/me/dashboard` and `/admin/dashboard` aggregate counts and revenue for owners and administrators respectively.

### 3.7 Payments and the ledger (PRD §6)

- Every order creates a `Payment` record (method chosen at checkout, amount = order total, status pending → completed/failed/refunded/cancelled). A `Transaction` ledger records debits/credits optionally tied to order, payment, and restaurant. Cash is recorded, not captured; online payment is selected but **no gateway is integrated** — this is the boundary of the money feature today.

### 3.8 Administration (PRD FR-45, FR-50…FR-52)

- `/admin/*` endpoints (all `[Authorize(Roles = Administrator)]`): application review (list/filter, details, approve/reject-with-reason), restaurant suspension/reinstatement, account listing and lock/unlock, all-orders and payments lists with filters, platform food-category CRUD, and the platform dashboard. Every list endpoint accepts filters and server-side paging.

### 3.9 Cross-cutting behaviors

- **One error shape, bare successes.** Any failure exits through a single problem-details factory: HTTP status, title, SCREAMING_SNAKE `code`, detail, `traceId`, and a per-field `errors` map on validation failures; business-rule violations are **422**. Successes return the bare payload. Enum values are JSON strings; timestamps are UTC with `Z`.
- **Versioning.** All routes live under `/api/v1`; OpenAPI/Scalar docs are development-only.
- **Background email.** Emails are scheduled onto Hangfire queues (registration and reset codes are *Critical*) and retried with backoff — a request succeeds even when the SMTP server is unavailable. The dashboard is at `/hangfire`.
- **Auditing.** The four catalog entities (food category/type/item, restaurant) are stamped with creation/modification times and the modifying user by a persistence interceptor; all other entities stamp creation time in their factories.
- **Credentials.** Real SMTP/Cloudinary/admin values are loaded from user secrets in Development; committed configuration contains labeled placeholders only.

## 4. External Interface Requirements

- **REST API (primary).** `https` + JWT bearer; base path `/api/v1`; JSON in/out; errors per §3.9. Full endpoint reference: [API.md](API.md).
- **Email (SMTP).** Gmail over MailKit, port 587, for verification, resend, and reset codes. Sender identity and credentials come from user secrets. Delivery failures never fail the triggering request.
- **Image storage (Cloudinary).** Restaurant/menu images upload as multipart form files, validated by shared Application rules (size/type), stored under the configured folder; stored files return a URL + storage id, and removal deletes by id. A provider-side failure surfaces as a descriptive API error, never a crash.
- **Frontend ↔ API.** The SPA calls the API through a dev proxy; it zod-parses every response, normalizes all errors into one client-side shape, and performs single-flight access-token refresh on 401.
- **Payment gateway.** Interface reserved (payment records + ledger exist); no external provider is called.

## 5. Non-Functional Requirements

- **Security (NFR-01, NFR-02, NFR-10).** Passwords hashed by Identity; JWT access tokens (15 min) with single-use refresh tokens (7 days); role claims on every protected endpoint; ownership checked per request; emails verified before sign-in; OTPs stored hashed and expiring; lockable accounts; secrets kept out of source control in user secrets.
- **Correctness and integrity (NFR-06, NFR-07).** Each command commits in one unit of work; order pricing, snapshots, ownership, and transitions are enforced in the domain (BR-02, BR-04, BR-08, BR-11).
- **Performance (NFR-05).** List and detail responses are SQL projections (paged in-database), dashboards aggregate in single round trips, and menus/details are cheap reads. Background email keeps request latency independent of SMTP speed. Note: observed 25-second responses during testing were caused by host memory starvation (SQL query-memory queueing), not application code.
- **Reliability (NFR-06).** Migrations, role seeding, and admin seeding run automatically at startup; failed email sends retry via Hangfire without failing the caller.
- **Maintainability (NFR-08).** Clean Architecture with strict inward dependencies; one CQRS slice per action; per-area mapping and filter conventions; no hand-written response mappers.
- **Auditability (NFR-09).** Audited catalog entities carry creation/modification stamps and modifier; order history and the transaction ledger reconstruct any order's life and money movement.
- **Usability (NFR-03, NFR-04).** The SPA gives role-specific shells with per-role theming, human-readable labels and currency for every API value, accessible names on interactive controls, route-change scroll restoration, and confirmation before destructive actions; it supports desktop, tablet, and mobile layouts.

## 6. Data Requirements

Sixteen domain entities over the Identity tables — full catalog in [erd.md](erd.md). Load-bearing requirements: enums persist as strings; order lines snapshot item name, price, and quantity, with `Restrict` delete behavior protecting them; `EmailOtp` stores only a hash plus purpose, expiry, and consumption; refresh tokens are unique and single-use; the cart's restaurant is nullable until the first item; a restaurant application is linked to its storefront only on approval.

## 7. Business Rules

The eleven normative rules — approval before ordering (BR-01), single-restaurant carts and orders (BR-02), owner isolation (BR-03), price snapshots (BR-04), availability (BR-05), pending-until-decision (BR-06), policy-bound cancellation (BR-07), valid transitions only (BR-08), suspension blocks ordering (BR-09), order ownership (BR-10), preview/placement pricing parity (BR-11) — are defined in the [PRD §7](PRD.md#7-business-rules) and enforced in the domain and handlers. Verification of each maps to the domain and integration test suites.

## 8. Design Constraints

- .NET 10, ASP.NET Core Web API only — no MVC views; React SPA is the sole client.
- Clean Architecture dependency rule: Domain ← Application ← Infrastructure ← Api, never outward.
- Versioned routes (`/api/v1`); URL-versioned breaking changes.
- SQL Server via EF Core; Hangfire on the same store.
- No committed secrets: user secrets in Development, placeholders in configuration.

## 9. Verification

- **Automated.** 80 domain tests cover entity rules and the order state machine (including that creation seeds the history and only valid transitions occur); 12 integration tests exercise managed dependencies for real (auth with real Identity + database, cart rules) with unmanaged dependencies (email, scheduler) recorded by test doubles.
- **Manual end-to-end.** A scripted user journey (register → verify → discover → cart → checkout → place → cancel → apply → admin approval → profile → sign-out) was executed against the running system on 2026-11-29; all functional flows pass. Known environmental caveats: image upload requires valid Cloudinary credentials, and very slow first loads of some endpoints indicate host memory pressure rather than application behavior.
- **Pending verification.** Cloudinary-backed uploads (blocked on corrected credentials) and email *content* (codes verified functionally end-to-end; inbox rendering left to the recipient).

## 10. Open Items

Inherited from the PRD's open decisions and this document's verification notes: online payment gateway integration; notification channels; delivery responsibility and the post-acceptance cancellation policy; revenue model; guest checkout; multi-staff restaurant accounts; valid Cloudinary credentials in user secrets.
