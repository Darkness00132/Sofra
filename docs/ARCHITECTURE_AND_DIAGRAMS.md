# Sofra — Architecture & System Diagrams

A comprehensive and detailed architectural reference for the **Sofra** platform (a multi-restaurant online food ordering platform), built entirely on the actual code in the repository across these layers:
`docs/`, `src/Sofra.Domain`, `src/Sofra.Application`, `src/Sofra.Infrastructure`, `src/Sofra.Api`, `src/frontend`, and `test/`.

---

## Table of Contents

1. [Project Overview & Tech Stack](#1-project-overview--tech-stack)
2. [Use Case Diagram](#2-use-case-diagram)
3. [Entity Relationship Diagram (ERD)](#3-entity-relationship-diagram-erd)
4. [Clean Architecture & System Architecture Diagram](#4-clean-architecture--system-architecture-diagram)
5. [Component Diagram](#5-component-diagram)
6. [Sequence Diagrams](#6-sequence-diagrams)
7. [Activity Diagram](#7-activity-diagram)
8. [Class Diagram](#8-class-diagram)
9. [Deployment Diagram](#9-deployment-diagram)

---

## 1. Project Overview & Tech Stack

```mermaid
flowchart TB
    subgraph FE["Frontend SPA — src/frontend"]
        FE_Core["React 19.3.1 + TypeScript ~6.0.2 + Vite 8"]
        FE_UI["Tailwind CSS v4 + shadcn + @base-ui/react + Lucide Icons + Sonner"]
        FE_State["TanStack Query v5 + TanStack Form v1 + Zustand v5 + Zod v4"]
        FE_HTTP["Axios 1.21.1 + React Router DOM v7 + Vite /api Proxy"]
    end

    subgraph BE["Backend REST API — .NET 10 (net10.0)"]
        API["Sofra.Api\nASP.NET Core Web API\nAsp.Versioning 10.2.3 (/api/v1)\nOpenAPI + Scalar 3.0.1\nSerilog.AspNetCore 10.0.0"]
        APP["Sofra.Application\nMediatR 15.0.0 (CQRS)\nFluentValidation 12.2.0\nMapster 10.0.14\nResult / Error Pattern"]
        INFRA["Sofra.Infrastructure\nEF Core 10.0.15 + SQL Server\nASP.NET Core Identity (Guid)\nJwtBearer 10.0.15\nMapster.EFCore 10.0.14"]
        DOM["Sofra.Domain\nRich Entities (16) + Enums (11)\nDomainException\nOrderPricing Domain Service\nMediatR.Contracts 2.0.1"]
    end

    subgraph JOBS["Background & Data"]
        SQL[("SQL Server\nSofra Database\nEF Core Migrations + Hangfire Tables")]
        HF["Hangfire 1.8.25\nSqlServer Storage\n2 Workers (Critical / Normal / Low)"]
    end

    subgraph EXT["External Services"]
        SMTP["Gmail SMTP (MailKit 4.18.2)\nPort 587 StartTLS"]
        CLD["Cloudinary (CloudinaryDotNet 1.29.3)\nRestaurant & Menu Item Images"]
    end

    subgraph QA["Testing & CI"]
        TESTS["xUnit 2.9.3 + FluentAssertions + Moq\nSofra.DomainTests\nSofra.ApplicationTests (SofraTests DB)"]
        CI["GitHub Actions (.github/workflows/ci.yml)\nubuntu-latest / .NET 10 restore, build, test"]
    end

    FE_HTTP -->|HTTPS JSON /api/v1| API
    API --> APP
    API --> INFRA
    INFRA --> APP
    INFRA --> DOM
    APP --> DOM
    INFRA --> SQL
    INFRA --> HF
    HF --> SQL
    HF -->|Async Email Jobs| SMTP
    INFRA -->|Image Upload / Delete| CLD
    TESTS -.->|Verifies| DOM
    TESTS -.->|Verifies| APP
    TESTS -.->|Verifies| INFRA
```

### Detailed Explanation (Project Overview & Tech Stack)

This diagram gives a comprehensive overview of the **Sofra** project and the technologies actually used in each layer, as defined in the project files (`*.csproj`, `package.json`, and `ci.yml`):

1. **Frontend (`src/frontend`)**:
   - A standalone single-page application (**SPA**), independent of the `.NET` solution (`Sofra.slnx`), built with **React 19.3.1**, **TypeScript ~6.0.2**, and the **Vite 8** build tool (defined in `src/frontend/package.json` and `vite.config.ts`).
   - **UI and design**: **Tailwind CSS v4** with **shadcn** components built on **@base-ui/react**, **lucide-react** icons, **sonner** notifications, and theme support (`next-themes` and a custom `ThemeProvider`).
   - **State management and validation**: Responsibilities are clearly separated; **TanStack React Query v5** manages server state (`server state`), **TanStack React Form v1** manages form state, **Zustand v5** (with `persist` under the name `sofra.auth`) holds only the authentication session, and the **Zod v4** library validates the data contracts coming from the API.
   - **Connectivity and routing**: Uses **Axios 1.21.1** (`src/frontend/src/shared/api/client.ts`) and **React Router DOM v7** (`src/frontend/src/app/router.tsx`), with a Vite development proxy that forwards `/api` requests to `https://localhost:7265`.

2. **Backend (`.NET 10` — `src/Sofra.*`)**:
   - **`Sofra.Domain`**: The pure domain layer with no dependencies on external frameworks except `MediatR.Contracts` (for the `IDomainEvent` interface) and `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (to inherit `AppUser` and `AppRole` with `Guid` keys). It contains the logic-rich entities (`Rich Entities`), enums (`Enums`), domain exceptions (`DomainException`), and the pricing service `OrderPricing`.
   - **`Sofra.Application`**: The application layer built with the **CQRS** pattern using **MediatR 15.0.0**, with automatic validation via **FluentValidation 12.2.0** (`ValidationBehavior`), object mapping via **Mapster 10.0.14**, and the `Result` / `Result<T>` pattern for error handling without throwing exceptions for flow control.
   - **`Sofra.Infrastructure`**: Responsible for data persistence via **Entity Framework Core 10.0.15** and **SQL Server**, **ASP.NET Core Identity**, generating **JWT Bearer** tokens (`JwtTokenProvider`), projecting queries directly inside SQL via **Mapster.EFCore** (`ProjectToType<TDto>`), in addition to running background jobs via **Hangfire 1.8.25**.
   - **`Sofra.Api`**: The HTTP edge built with **ASP.NET Core Web API**, with route versioning (`Asp.Versioning.OpenApi` for the `/api/v1/...` path), interactive development documentation via **OpenAPI + Scalar 3.0.1**, request logging via **Serilog.AspNetCore 10.0.0**, and a unified exception handler (`GlobalExceptionHandler`).

3. **Databases, integrations, and tests**:
   - **SQL Server & Hangfire**: The `Sofra` database hosts the application tables, Identity tables, and Hangfire tables together, and Hangfire servers run with a maximum of two workers (`WorkerCount = 2`) across 3 queues (`critical`, `normal`, `low`).
   - **External services**: **Gmail SMTP** via the **MailKit 4.18.2** library (port `587` with `StartTLS`) for sending verification codes and password recovery, and **Cloudinary** (`CloudinaryDotNet 1.29.3`) for storing and deleting restaurant and dish images.
   - **Testing and continuous integration (CI)**: Two test projects (`test/Sofra.DomainTests` and `test/Sofra.ApplicationTests`) using **xUnit 2.9.3**, **FluentAssertions**, and **Moq**, with an automated build and test pipeline in `.github/workflows/ci.yml`.

---

## 2. Use Case Diagram

```mermaid
flowchart LR
    Guest(["Guest\n(Unauthenticated)"])
    Customer(["Customer\n(Role: Customer)"])
    Owner(["Restaurant Owner\n(Role: Restaurant + OwnerId)"])
    Admin(["Administrator\n(Role: Administrator)"])

    subgraph UC_Public["Public & Authentication — AuthController, Discovery, FoodCategories"]
        UC1(["Browse & Search Approved Restaurants\nGET /restaurants, /restaurants/{id}"])
        UC2(["View Public Restaurant Menu\nGET /restaurants/{id}/menu"])
        UC3(["List Platform Food Categories\nGET /food-categories"])
        UC4(["Register & Verify Email OTP\nPOST /auth/register, /verify-email, /resend-verification"])
        UC5(["Login, Refresh Token & Logout\nPOST /auth/login, /refresh, /logout"])
        UC6(["Forgot & Reset Password via OTP\nPOST /auth/forgot-password, /reset-password"])
    end

    subgraph UC_Customer["Customer Operations — Profile, Cart, CustomerOrders, MyApplications"]
        UC7(["View & Update Profile Phone\nGET/PUT /auth/me"])
        UC8(["Manage Single-Restaurant Cart\nGET/DELETE /cart, POST/PUT/DELETE /cart/items"])
        UC9(["Preview Order Charges\nPOST /orders/preview"])
        UC10(["Place Order & Track Order History\nPOST /orders, GET /orders, GET /orders/{id}"])
        UC11(["Cancel Pending Order\nPOST /orders/{id}/cancel"])
        UC12(["Apply to Open Restaurant & Track Status\nPOST /restaurants/apply, GET /restaurants/my-applications"])
    end

    subgraph UC_Owner["Restaurant Owner Operations — MyRestaurant, Menu, OwnerOrders, Dashboard"]
        UC13(["Manage Own Storefront & Toggle Orders\nGET/PUT/PATCH /restaurants/me"])
        UC14(["Upload / Remove Restaurant Cover Image\nPOST/DELETE /restaurants/me/image"])
        UC15(["Manage Menu Types & Food Items\nCRUD /restaurants/me/menu/types & items"])
        UC16(["Toggle Item Availability & Manage Item Images\nPATCH .../availability, POST/DELETE .../image"])
        UC17(["Process Incoming Orders\nGET /restaurants/orders, POST .../status\n(Accept/Reject/Preparing/Ready/Completed)"])
        UC18(["View Restaurant Sales Dashboard\nGET /restaurants/dashboard"])
    end

    subgraph UC_Admin["Platform Administration — /admin/* Controllers"]
        UC19(["Review & Approve/Reject Applications\nGET/POST /admin/restaurant-applications"])
        UC20(["List, Suspend & Reinstate Restaurants\nGET/POST /admin/restaurants"])
        UC21(["Manage Platform Accounts & Lock/Unlock\nGET /admin/accounts, PATCH .../lock"])
        UC22(["Manage Platform Food Categories\nPOST/PUT/DELETE /admin/food-categories"])
        UC23(["Inspect All Platform Orders & Payments\nGET /admin/orders, GET /admin/payments"])
        UC24(["View Platform Dashboard Metrics\nGET /admin/dashboard"])
    end

    Guest --> UC1
    Guest --> UC2
    Guest --> UC3
    Guest --> UC4
    Guest --> UC5
    Guest --> UC6

    Customer --> UC1
    Customer --> UC2
    Customer --> UC3
    Customer --> UC5
    Customer --> UC7
    Customer --> UC8
    Customer --> UC9
    Customer --> UC10
    Customer --> UC11
    Customer --> UC12

    Owner --> UC7
    Owner --> UC13
    Owner --> UC14
    Owner --> UC15
    Owner --> UC16
    Owner --> UC17
    Owner --> UC18

    Admin --> UC7
    Admin --> UC19
    Admin --> UC20
    Admin --> UC21
    Admin --> UC22
    Admin --> UC23
    Admin --> UC24
```

### Detailed Explanation (Use Case Diagram)

The use case diagram reflects the four real actors defined in the authorization system (`Roles.cs`, the Controllers, and `docs/SRS.md`) and their corresponding controllers (`Controllers`) and frontend routes:

1. **Unregistered visitor (`Guest — Unauthenticated`)**:
   - Can browse approved restaurants, search them, and filter them by category or by whether they accept orders via `RestaurantDiscoveryController` (`/api/v1/restaurants`), view available menus via `RestaurantMenuController` (`/api/v1/restaurants/{restaurantId}/menu`), and view categories via `FoodCategoriesController`.
   - Can perform the public authentication operations in `AuthController`: create an account (`POST /auth/register`), confirm email with an OTP code (`verify-email`), resend the verification code (`resend-verification`), log in (`login`), refresh the token (`refresh`), log out (`logout`), and recover the password (`forgot-password` and `reset-password`).

2. **Customer (`Customer` — the `Customer` role)**:
   - Every new customer automatically gets the `Customer` role upon registration (`RegisterCommandHandler`).
   - Manages their profile (phone number) via `ProfileController` (`/api/v1/auth/me`).
   - Manages a shopping cart tied to only one restaurant at a time (**BR-02**) via `CartController` (`/api/v1/cart`).
   - Previews the final cost (tax + delivery fee) via `POST /orders/preview`, creates orders and tracks their history and details, and cancels orders that are still in the `Pending` state via `CustomerOrdersController`.
   - Can apply to open a restaurant and track the status of their applications via `MyRestaurantApplicationsController` (`/restaurants/apply` and `/restaurants/my-applications`).

3. **Restaurant owner (`Restaurant Owner` — the `Restaurant` role + `OwnerId` ownership)**:
   - The user automatically gets the `Restaurant` role as soon as the administrator approves their restaurant application (`UpdateApplicationStatusCommandHandler`).
   - All owner-specific controllers (`MyRestaurantController`, `MyRestaurantMenuController`, `OwnerOrdersController`, `RestaurantDashboardController`) are protected with `[Authorize]` and programmatically verify restaurant ownership via `r.OwnerId == userId` to ensure data isolation (**BR-03**).
   - Manages the restaurant data, the order-acceptance status, and the cover image; builds the menu (menu types `FoodType` under the platform categories `FoodCategory`, and items `FoodItem` with their availability and images); processes incoming orders; and views their sales dashboard (`GET /restaurants/dashboard`).

4. **Platform administrator (`Administrator` — the `Administrator` role)**:
   - All administrative controllers (`RestaurantApplicationReviewController`, `RestaurantSuspensionController`, `PlatformAccountsController`, `PlatformFoodCategoriesController`, `PlatformOrdersController`, `PlatformPaymentsController`, `PlatformDashboardController`) are restricted with `[Authorize(Roles = Roles.Administrator)]`.
   - Reviews restaurant applications and approves or rejects them with a stated reason, suspends restaurants or reinstates them, browses accounts and locks or unlocks them, manages the global food categories, and monitors all orders, payments, and performance indicators on the platform dashboard.

---

## 3. Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    AppUser ||--o{ Cart : owns
    Restaurant |o--o{ Cart : holds
    Cart ||--o{ CartItem : contains
    FoodItem ||--o{ CartItem : referenced_by

    FoodCategory ||--o{ FoodType : classifies
    Restaurant ||--o{ FoodType : owns
    FoodType ||--o{ FoodItem : contains

    AppUser ||--o{ Order : places
    Restaurant ||--o{ Order : fulfils
    Order ||--o{ OrderItem : contains
    FoodItem ||--o{ OrderItem : snapshots
    Order ||--o{ OrderStatusHistory : tracks
    AppUser |o--o{ OrderStatusHistory : changed_by

    Order ||--o{ Payment : paid_via
    Order |o--o{ Transaction : order_ledger
    Payment |o--o{ Transaction : payment_ledger
    Restaurant |o--o{ Transaction : restaurant_ledger

    AppUser ||--o{ EmailOtp : receives
    AppUser ||--o{ RefreshToken : holds
    AppUser ||--o{ Restaurant : owns
    AppUser ||--o{ RestaurantApplication : applies
    AppUser |o--o{ RestaurantApplication : reviewed_by
    Restaurant |o--o{ RestaurantApplication : created_from
    AppUser }o--o{ AppRole : assigned_via_AspNetUserRoles

    AppUser {
        Guid Id PK
        string UserName
        string Email
        bool EmailConfirmed
        string PhoneNumber
        bool LockoutEnabled
        DateTimeOffset LockoutEnd
    }

    AppRole {
        Guid Id PK
        string Name
        string NormalizedName
    }

    Cart {
        Guid Id PK
        Guid UserId FK
        Guid RestaurantId FK
    }

    CartItem {
        Guid Id PK
        Guid CartId FK
        Guid FoodItemId FK
        int Quantity
    }

    FoodCategory {
        Guid Id PK
        string Name UK
        string Description
        DateTimeOffset CreatedAt
        DateTimeOffset LastModifiedAt
        Guid ModifiedBy
    }

    FoodType {
        Guid Id PK
        string Name
        string Description
        Guid FoodCategoryId FK
        Guid RestaurantId FK
        DateTimeOffset CreatedAt
        DateTimeOffset LastModifiedAt
        Guid ModifiedBy
    }

    FoodItem {
        Guid Id PK
        string Name
        string Description
        decimal Price
        string ImageUrl
        string ImagePublicId
        FoodAvailability Availability
        Guid FoodTypeId FK
        DateTimeOffset CreatedAt
        DateTimeOffset LastModifiedAt
        Guid ModifiedBy
    }

    Restaurant {
        Guid Id PK
        string Name
        string Address
        string Phone
        string Description
        RestaurantStatus Status
        Guid OwnerId FK
        bool IsAcceptingOrders
        string ImageUrl
        string ImagePublicId
        DateTimeOffset CreatedAt
        DateTimeOffset LastModifiedAt
        Guid ModifiedBy
    }

    RestaurantApplication {
        Guid Id PK
        Guid ApplicantId FK
        string RestaurantName
        string Address
        string Phone
        string Description
        string Documents
        RestaurantStatus Status
        string RejectionReason
        DateTime ReviewedAt
        Guid ReviewedByUserId FK
        Guid RestaurantId FK
        DateTime CreatedAt
    }

    Order {
        Guid Id PK
        Guid CustomerId FK
        Guid RestaurantId FK
        FulfilmentType FulfilmentType
        PaymentMethod PaymentMethod
        OrderStatus Status
        DeliveryStatus DeliveryStatus
        decimal Subtotal
        decimal Tax
        decimal DeliveryFee
        decimal Discount
        decimal Total
        string DeliveryAddress
        DateTime CreatedAt
        DateTime CompletedAt
    }

    OrderItem {
        Guid Id PK
        Guid OrderId FK
        Guid FoodItemId FK
        int Quantity
        decimal Price
    }

    OrderStatusHistory {
        Guid Id PK
        Guid OrderId FK
        OrderStatus Status
        Guid ChangedByUserId FK
        string Reason
        DateTime ChangedAt
    }

    Payment {
        Guid Id PK
        Guid OrderId FK
        decimal Amount
        PaymentMethod PaymentMethod
        PaymentStatus Status
        string Metadata
        DateTime PaidAt
    }

    Transaction {
        Guid Id PK
        Guid OrderId FK
        Guid PaymentId FK
        Guid RestaurantId FK
        TransactionType Type
        decimal Amount
        string Description
        string ReferenceNumber
        TransactionStatus Status
        DateTime CreatedAt
    }

    EmailOtp {
        Guid Id PK
        Guid UserId FK
        OtpPurpose Purpose
        string CodeHash
        DateTime ExpiresAt
        DateTime UsedAt
        DateTime CreatedAt
    }

    RefreshToken {
        Guid Id PK
        Guid UserId FK
        string Token UK
        DateTime ExpiresAt
        DateTime RevokedAt
        DateTime CreatedAt
    }
```

### Detailed Explanation (Entity Relationship Diagram — ERD)

The Entity Relationship Diagram (ERD) represents the actual database as defined in the entities of `src/Sofra.Domain/Entities`, the EF Core configurations in `src/Sofra.Infrastructure/Persistent/Configurations`, and `SofraDbContext.cs`:

1. **General database conventions**:
   - All primary keys (`PK`) are of type `Guid`, except for the internal ASP.NET Core Identity tables (`AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`).
   - All enums (`Enums`) are stored as strings with a maximum length of `nvarchar(32)` through a global convention in `SofraDbContext.ConfigureConventions`.
   - All monetary fields (`Price`, `Subtotal`, `Tax`, `DeliveryFee`, `Discount`, `Total`, `Amount`) are configured with `decimal(18,2)` precision.
   - Only four entities inherit `AuditableEntity` (`FoodCategory`, `FoodType`, `FoodItem`, `Restaurant`), and their `CreatedAt`, `LastModifiedAt`, and `ModifiedBy` fields are stamped automatically by `AuditableEntityInterceptor` (note that `ModifiedBy` is a `Guid?` column not linked to a foreign key).

2. **Identity and security tables (`AppUser`, `AppRole`, `EmailOtp`, `RefreshToken`)**:
   - `AppUser` (`AspNetUsers`) and `AppRole` (`AspNetRoles`) are related by an `N:M` relationship through the standard Identity table. `EmailConfirmed` is used to block login before email confirmation, and `LockoutEnabled` / `LockoutEnd` are used to lock accounts administratively.
   - `EmailOtp` is actually stored in a table named **`PasswordResetOtps`** (as in `EmailOtpConfiguration.cs`: `builder.ToTable("PasswordResetOtps")`), and it serves two purposes via `OtpPurpose` (`VerifyEmail` and `ResetPassword`), with only a `SHA256` hash stored in `CodeHash` (`nvarchar(128)`).
   - `RefreshToken` enforces a unique index (`Unique Index`) on `Token` (`nvarchar(200)`) and is linked to `AppUser` with `Cascade` delete behavior.

3. **Restaurant and menu tables (`Restaurant`, `RestaurantApplication`, `FoodCategory`, `FoodType`, `FoodItem`)**:
   - `RestaurantApplication` contains `ApplicantId` (`Restrict`), the optional `ReviewedByUserId` (`Restrict`), and the optional `RestaurantId` (`SetNull`), which stays empty until the administrator approves and a `Restaurant` record is created.
   - `FoodCategory` (unique index on `Name`) classifies `FoodType` (`Restrict` to prevent deleting a category in use), while `Restaurant` owns multiple `FoodType` (`Cascade`), and each `FoodType` contains multiple `FoodItem` (`Cascade`).

4. **Cart, order, and payment tables (`Cart`, `CartItem`, `Order`, `OrderItem`, `OrderStatusHistory`, `Payment`, `Transaction`)**:
   - `Cart.RestaurantId` is optional (`SetNull`) because the cart is empty until the first item is added, and deleting a `FoodItem` that is in a cart is prevented (`Restrict`).
   - `Order` stores a snapshot of prices and amounts at the moment of purchase (**BR-04, BR-11**) and is linked to `CustomerId` and `RestaurantId` with `Restrict` behavior.
   - `OrderItem` stores the `Price` at purchase time and is linked to `FoodItem` with `Restrict` behavior to protect historical invoices from item deletion.
   - `OrderStatusHistory` records every status transition (including the initial `Pending` state) with `ChangedByUserId` (`Restrict`) and `Reason`.
   - `Payment.OrderId` is specifically set to `Restrict` to avoid the double cascade-delete path in SQL Server between `Order → Payment → Transaction` and `Order → Transaction`. All `Transaction` links (`OrderId`, `PaymentId`, `RestaurantId`) are optional with `SetNull` behavior.

---

## 4. Clean Architecture & System Architecture Diagram

```mermaid
flowchart TB
    subgraph ClientTier["Presentation Client — Browser"]
        SPA["React 19 SPA (src/frontend)\nApp Shells: Auth, Customer, Owner, Admin\nZustand (sofra.auth) + TanStack Query + Axios Client"]
    end

    subgraph ApiLayer["Sofra.Api — HTTP Edge (Outermost Layer)"]
        Middleware["Pipeline: Serilog -> CORS -> GlobalExceptionHandler -> HTTPS -> AuthN -> AuthZ"]
        Controllers["19 Audience-Split Controllers (/api/v1/*)\n+ ApiErrorResponseFactory + CurrentUser"]
        Docs["OpenAPI + Scalar UI (/scalar/v1)\nHangfire Dashboard (/hangfire)"]
    end

    subgraph AppLayer["Sofra.Application — Use Cases & CQRS"]
        MediatR["MediatR 15 + ValidationBehavior(TReq, TRes)"]
        Handlers["8 Feature Areas (Commands, Queries, Validators, Mapster IRegister)"]
        Ports["Outbound Ports (Interfaces)\nIRepository(T), IUnitOfWork, ICurrentUser\nITokenProvider, IEmailSender, IFileStorage, IJobScheduler"]
    end

    subgraph DomainLayer["Sofra.Domain — Core Business Model (Innermost Layer)"]
        Entities["16 Rich Entities (Private Setters + Factory/Mutators)"]
        DomainLogic["Order State Machine + Cart Single-Restaurant Guard\nOrderPricing Service + DomainException + 11 Enums"]
    end

    subgraph InfraLayer["Sofra.Infrastructure — Persistence & Adapters"]
        EFCore["SofraDbContext + 14 IEntityTypeConfiguration\nAuditableEntityInterceptor + Migrations + Seeders"]
        Repos["12 Specialized Repositories (SQL Mapster ProjectToType) + UnitOfWork"]
        Adapters["Adapters:\nJwtTokenProvider | HangfireJobScheduler\nGmailEmailSender | CloudinaryFileStorage"]
    end

    subgraph ExternalAndDB["Data Store & External Systems"]
        DB[("SQL Server\nSofra DB + Hangfire Storage")]
        SMTP["Gmail SMTP (:587)"]
        CLD["Cloudinary CDN"]
    end

    SPA -->|HTTPS JSON + JWT Bearer| Middleware
    Middleware --> Controllers
    Controllers -->|Send Command / Query| MediatR
    MediatR --> Handlers
    Handlers -->|Uses Domain Rules| DomainLogic
    Handlers -->|Mutates / Validates| Entities
    Handlers -->|Depends on Interfaces| Ports
    Controllers -.->|Implements ICurrentUser| Ports

    Repos -.->|Implements Repositories & UoW| Ports
    Adapters -.->|Implements Token, Jobs, Email, Storage| Ports
    EFCore --> Entities
    Repos --> EFCore
    EFCore --> DB
    Adapters --> DB
    Adapters --> SMTP
    Adapters --> CLD
    ApiLayer --> Docs
```

### Detailed Explanation (Clean Architecture & System Architecture Diagram)

This diagram shows the **Clean Architecture** structure and the strict inward flow of dependencies:

`Sofra.Domain` ← `Sofra.Application` ← `Sofra.Infrastructure` ← `Sofra.Api`

1. **Domain layer (`src/Sofra.Domain`) — the pure core**:
   - Does not depend on any other layer. It contains the standardized business rules (**BR-01…BR-11**) inside the entities themselves (such as preventing the mixing of two restaurants in `Cart.EnsureSameRestaurant`, the order state machine in `Order`, and cost calculation in `OrderPricing`).
   - Every entity has a private constructor (`private constructor`), factory methods (`Create` or `FromApprovedApplication`), and explicit state mutators, and throws a `DomainException` when any rule is violated.

2. **Application layer (`src/Sofra.Application`) — use case orchestration**:
   - Depends only on `Sofra.Domain`. Receives requests via `MediatR` and passes them first through `ValidationBehavior` to run the `FluentValidation` validators.
   - Defines the interfaces (Ports) such as `IRepository<T>`, `IOrderRepository`, `IUnitOfWork`, `ICurrentUser`, `IEmailSender`, `IFileStorage`, `ITokenProvider`, and `IJobScheduler`, and always returns `Result` or `Result<T>` with a typed `Error` (`Validation`, `NotFound`, `Conflict`, `BusinessRule`, `Unauthorized`, `Forbidden`, `InternalFailure`).

3. **Infrastructure layer (`src/Sofra.Infrastructure`) — external implementation and data**:
   - Depends on `Application` and `Domain` and implements all the interfaces through the repositories (`Repositories`) and `SofraDbContext`.
   - Uses `ProjectToType<TDto>` from `Mapster.EFCore` to project data directly in SQL queries without loading entities into memory on reads, while using `AuditableEntityInterceptor` to stamp modifications automatically.
   - Provides the external adapters: `JwtTokenProvider`, `HangfireJobScheduler`, `GmailEmailSender`, `CloudinaryFileStorage`, and the services hosted at startup (`ApplyMigrationsHostedService` ← `RolesSeedingService` ← `AdminSeedingService`).

4. **API layer (`src/Sofra.Api`) and client (`src/frontend`)**:
   - `Sofra.Api` aggregates the configuration (`AddApplication`, `AddInfrastructure`, `AddApi`, `AddJwtAuthentication`) and implements `ICurrentUser` via `HttpContextAccessor`.
   - All errors are converted to a unified `ProblemDetails` format via `ApiErrorResponseFactory` (with `code`, `traceId`, and `errors`), while successful responses return the payload directly without an envelope.
   - The `src/frontend` frontend communicates with `/api/v1` via Axios, validates every response with Zod, and converts any failure into an `ApiError`.

---

## 5. Component Diagram

```mermaid
flowchart LR
    subgraph FrontendComponents["src/frontend/src — Modular Feature Slices"]
        direction TB
        F_App["app/\nrouter.tsx, role-home.tsx, profile-sync.tsx\n4 Layouts: Auth, App, Owner, Admin"]
        F_Shared["shared/\napi/client.ts (401 Single-Flight Refresh)\nstores/auth.store.ts (Zustand)\nRequireAuth, RequireRoles, error-mapper, ui/"]
        F_Features["9 Feature Slices (models, service, pages, routes)\nauth | discovery | carts | orders | menus\nmy-restaurant | restaurant-applications\nrestaurant-orders | admin"]
        F_App --> F_Shared
        F_App --> F_Features
        F_Features --> F_Shared
    end

    subgraph ApiComponents["src/Sofra.Api — 19 Controllers & Cross-Cutting"]
        direction TB
        C_Public["Public & Auth:\nAuthController, ProfileController\nFoodCategoriesController\nRestaurantDiscoveryController, RestaurantMenuController"]
        C_Customer["Customer:\nCartController, CustomerOrdersController\nMyRestaurantApplicationsController"]
        C_Owner["Restaurant Owner:\nMyRestaurantController, MyRestaurantMenuController\nOwnerOrdersController, RestaurantDashboardController"]
        C_Admin["Administrator:\nRestaurantApplicationReviewController, RestaurantSuspensionController\nPlatformAccountsController, PlatformDashboardController\nPlatformFoodCategoriesController, PlatformOrdersController\nPlatformPaymentsController"]
        C_Infra["Cross-Cutting:\nGlobalExceptionHandler, ApiErrorResponseFactory\nErrorExtensions, UtcDateTimeJsonConverter, CurrentUser"]
    end

    subgraph AppComponents["src/Sofra.Application — 8 CQRS Feature Areas"]
        direction TB
        A_Pipe["ValidationBehavior + Mapster IRegister Configs"]
        A_Areas["Features:\nAuthentication (10) | Carts (5) | Discovery (2)\nFoodCategories (4) | Menus (10) | Orders (11)\nRestaurants (13) | Admin (6)"]
        A_Helpers["EmailHtmlGenerator, ImageUploadRules, PagedResult"]
    end

    subgraph InfraComponents["src/Sofra.Infrastructure — Persistence & Integrations"]
        direction TB
        I_Data["Persistent:\nSofraDbContext, 14 Configurations\nAuditableEntityInterceptor\nApplyMigrationsHostedService"]
        I_Repos["Repositories:\nRepository(T), UnitOfWork, AccountRepository\nCartRepository, OrderRepository, MenuRepository\nFoodCategoryRepository, FoodItemRepository\nRestaurantRepository, RestaurantApplicationRepository\nPaymentRepository, RefreshTokenRepository"]
        I_Services["Services & Seeders:\nRolesSeedingService, AdminSeedingService\nJwtTokenProvider, HangfireJobScheduler\nGmailEmailSender, CloudinaryFileStorage"]
    end

    FrontendComponents -->|REST /api/v1| ApiComponents
    C_Public --> A_Pipe
    C_Customer --> A_Pipe
    C_Owner --> A_Pipe
    C_Admin --> A_Pipe
    A_Pipe --> A_Areas
    A_Areas --> A_Helpers
    A_Areas --> I_Repos
    A_Areas --> I_Services
    I_Repos --> I_Data
```

### Detailed Explanation (Component Diagram)

The component diagram details the internal breakdown of each project in the system and the actual files inside it:

1. **Frontend components (`src/frontend/src`)**:
   - **`app/`**: Contains the unified router `router.tsx`, which splits the application into 4 visual layouts (`AuthLayout`, `AppLayout` with the `theme-market` theme, `OwnerLayout` with the `theme-kitchen` theme, and `AdminLayout` with the `theme-console` theme), in addition to `RoleHome` and `ProfileSync` (to fetch roles automatically after login).
   - **`shared/`**: Contains `api/client.ts` (with an interceptor that adds `Bearer` and handles 401 via a single-flight refresh `refreshInFlight`), the `auth.store.ts` store, the route guards `RequireAuth` and `RequireRoles`, the error mapper `error-mapper.ts`, and the UI components in `components/ui/`.
   - **`features/`**: 9 fully independent slices (`auth`, `discovery`, `carts`, `orders`, `menus`, `my-restaurant`, `restaurant-applications`, `restaurant-orders`, `admin`), each following the unified structure (`models/schemas.ts`, `service/api.ts`, `pages/`, `routes.tsx`, and `hooks/` when needed).

2. **API components (`src/Sofra.Api/Controllers`)**:
   - **19 controllers** organized by target audience rather than by tables:
     - **Public and authentication**: `AuthController`, `ProfileController`, `FoodCategoriesController`, `RestaurantDiscoveryController`, `RestaurantMenuController`.
     - **Customer**: `CartController`, `CustomerOrdersController`, `MyRestaurantApplicationsController`.
     - **Restaurant owner**: `MyRestaurantController`, `MyRestaurantMenuController`, `OwnerOrdersController`, `RestaurantDashboardController`.
     - **Administrator**: `RestaurantApplicationReviewController`, `RestaurantSuspensionController`, `PlatformAccountsController`, `PlatformDashboardController`, `PlatformFoodCategoriesController`, `PlatformOrdersController`, `PlatformPaymentsController`.

3. **Application components (`src/Sofra.Application/Features`)**:
   - **8 feature areas** containing 61 actions (Commands & Queries) with `FluentValidation` validators and `Mapping/` files (`IRegister`) for Mapster, in addition to `EmailHtmlGenerator` for building HTML templates for emails, and `ImageUploadRules` for validating images before sending them to Cloudinary.

4. **Infrastructure components (`src/Sofra.Infrastructure`)**:
   - 12 specialized repositories inheriting from `Repository<T>` with filtering extensions (`QueryableExtensions` for orders, payments, restaurants, categories, and join applications), `UnitOfWork` for transaction management (`BeginTransactionAsync` / `CommitTransactionAsync` / `RollbackTransactionAsync`), and the configuration, scheduling, messaging, and image storage services.

---

## 6. Sequence Diagrams

### 6.1 Registration, Email OTP Verification, Login & Single-Flight Token Refresh

```mermaid
sequenceDiagram
    actor User
    participant SPA as React SPA + Axios client.ts
    participant AuthCtrl as AuthController
    participant RegH as RegisterCommandHandler
    participant VerH as VerifyEmailCommandHandler
    participant LoginH as LoginCommandHandler
    participant RefH as RefreshAccessTokenCommandHandler
    participant JWT as JwtTokenProvider
    participant Jobs as HangfireJobScheduler
    participant Email as GmailEmailSender (MailKit)
    participant DB as SQL Server (SofraDbContext)

    Note over User,DB: 1) User Registration & Queued Verification OTP
    User->>SPA: Submit Register (email, password)
    SPA->>AuthCtrl: POST /api/v1/auth/register
    AuthCtrl->>RegH: Send(RegisterCommand)
    RegH->>DB: FindByEmailAsync & Create AppUser (EmailConfirmed=false) + Add Role "Customer"
    RegH->>DB: Mark old VerifyEmail OTPs used & Add new EmailOtp (SHA256 CodeHash, 10m TTL)
    RegH->>Jobs: Schedule(emailSender.SendAsync, Critical)
    RegH-->>AuthCtrl: Result.Success()
    AuthCtrl-->>SPA: 204 No Content
    Jobs--)Email: Background Worker executes SMTP Send (Port 587)
    Email--)User: Delivers 6-digit OTP email

    Note over User,DB: 2) Email Verification
    User->>SPA: Enter 6-digit OTP
    SPA->>AuthCtrl: POST /api/v1/auth/verify-email
    AuthCtrl->>VerH: Send(VerifyEmailCommand)
    VerH->>DB: Lookup active EmailOtp by SHA256(otp) & Purpose=VerifyEmail
    VerH->>DB: Set EmailConfirmed = true & MarkUsed() + SaveChanges
    VerH-->>AuthCtrl: Result.Success()
    AuthCtrl-->>SPA: 204 No Content

    Note over User,DB: 3) Login & Profile Role Sync
    User->>SPA: Submit Login
    SPA->>AuthCtrl: POST /api/v1/auth/login
    AuthCtrl->>LoginH: Send(LoginCommand)
    LoginH->>DB: CheckPasswordAsync, EmailConfirmed, IsLockedOutAsync
    LoginH->>JWT: GenerateTokensAsync(user)
    JWT->>DB: Insert RefreshToken (7 days) & SaveChanges
    JWT-->>LoginH: TokenPair (15m JWT + RefreshToken)
    LoginH-->>AuthCtrl: LoginResponse
    AuthCtrl-->>SPA: 200 OK (tokens + AuthUserResponse)
    SPA->>AuthCtrl: GET /api/v1/auth/me (ProfileSync fetches roles)

    Note over User,DB: 4) Concurrent 401 Single-Flight Token Refresh
    SPA->>AuthCtrl: Protected API calls (expired JWT) -> 401
    SPA->>AuthCtrl: Single bare axios POST /api/v1/auth/refresh
    AuthCtrl->>RefH: Send(RefreshAccessTokenCommand)
    RefH->>DB: FindWithUserAsync(refreshToken)
    RefH->>RefH: storedToken.Revoke() (Single-use)
    RefH->>JWT: GenerateTokensAsync(user) -> new TokenPair
    RefH->>DB: SaveChangesAsync
    RefH-->>SPA: 200 OK (New Access & Refresh Tokens)
    SPA->>AuthCtrl: Replay queued requests with new Bearer JWT
```

#### Detailed Explanation (6.1 — Registration, Email Verification, Login, and Token Refresh)

- **Registration and sending the OTP (`AuthController.Register` ← `RegisterCommandHandler`)**: Creates the user with `EmailConfirmed = false` and assigns them the `Roles.Customer` role via `UserManager<AppUser>`, disables any old verification codes, then creates an `EmailOtp` with the purpose `OtpPurpose.VerifyEmail` (valid for 10 minutes, stored as a `SHA256` hash in the `PasswordResetOtps` table) and schedules its sending via `HangfireJobScheduler` in the `JobCriticality.Critical` queue to be executed by `GmailEmailSender` (MailKit on port 587) without delaying the `204 No Content` response.
- **Email confirmation and login (`VerifyEmailCommandHandler` and `LoginCommandHandler`)**: Verifies that the code hash matches and is still valid, then sets `EmailConfirmed = true`. On login in `LoginCommandHandler`, login is rejected if the email is not confirmed (`EMAIL_NOT_CONFIRMED`) or the account is locked (`ACCOUNT_LOCKED`), and on success `JwtTokenProvider` issues a JWT access token (15 minutes) and a `RefreshToken` (7 days). Afterwards, the `ProfileSync` component (`src/frontend/src/app/profile-sync.tsx`) calls the `GET /api/v1/auth/me` endpoint to sync the roles into `useAuthStore`.
- **Single-flight refresh (`RefreshAccessTokenCommandHandler` and `client.ts`)**: When the JWT expires and a `401` appears, the `refreshInFlight` variable in `src/frontend/src/shared/api/client.ts` ensures that only one `axios.post` request is sent to `/auth/refresh` for all concurrent requests, and the server revokes the old token (`storedToken.Revoke()`) before issuing a new token pair, then the pending requests are automatically retried.

### 6.2 Single-Restaurant Cart & Checkout / Order Placement

```mermaid
sequenceDiagram
    actor Customer
    participant SPA as React SPA (useCheckout)
    participant CartCtrl as CartController
    participant AddCartH as AddCartItemCommandHandler
    participant OrdCtrl as CustomerOrdersController
    participant PrevH as PreviewOrderCommandHandler
    participant PlaceH as PlaceOrderCommandHandler
    participant Pricing as OrderPricing (Domain)
    participant DB as SQL Server

    Note over Customer,DB: 1) Add Item to Cart (BR-02 & BR-05)
    Customer->>SPA: Click "Add to Cart"
    SPA->>CartCtrl: POST /api/v1/cart/items { foodItemId, quantity }
    CartCtrl->>AddCartH: Send(AddCartItemCommand)
    AddCartH->>DB: foodItems.FindForCartAsync(foodItemId)
    AddCartH->>AddCartH: Verify IsAvailable & RestaurantAcceptingOrders
    AddCartH->>DB: carts.FindForUserAsync(userId) (or Cart.Create)
    AddCartH->>AddCartH: cart.AddItem(CartItemSource, qty) -> checks EnsureSameRestaurant
    alt Different Restaurant in Cart
        AddCartH-->>CartCtrl: Result.Failure(CART_RESTAURANT_MISMATCH)
        CartCtrl-->>SPA: 409 Conflict (Prompt user to clear cart)
    else Same Restaurant or Empty Cart
        AddCartH->>DB: SaveChangesAsync & ProjectToType(CartResponse)
        AddCartH-->>CartCtrl: CartResponse
        CartCtrl-->>SPA: 200 OK (Updated Cart)
    end

    Note over Customer,DB: 2) Checkout Charges Preview (BR-11)
    Customer->>SPA: Select FulfilmentType & DeliveryAddress
    SPA->>OrdCtrl: POST /api/v1/orders/preview
    OrdCtrl->>PrevH: Send(PreviewOrderCommand)
    PrevH->>DB: Load Cart + Restaurant (CanAcceptNewOrders)
    PrevH->>Pricing: Calculate(subtotal, fulfilmentType, OrderFeesOptions)
    Pricing-->>PrevH: OrderCharges (14% Tax, 15 or 0 DeliveryFee, Total)
    PrevH-->>OrdCtrl: OrderPreviewResponse
    OrdCtrl-->>SPA: 200 OK (Live Charges Breakdown)

    Note over Customer,DB: 3) Place Order & Snapshot Prices (BR-04 & BR-11)
    Customer->>SPA: Click "Place Order"
    SPA->>OrdCtrl: POST /api/v1/orders { fulfilmentType, paymentMethod, deliveryAddress }
    OrdCtrl->>PlaceH: Send(PlaceOrderCommand)
    PlaceH->>DB: Load Cart + CartItems + Restaurant
    PlaceH->>PlaceH: Order.Create(...) -> seeds StatusHistory (Pending)
    loop Each CartItem
        PlaceH->>PlaceH: Verify foodItem.IsAvailable & order.AddItem(id, qty, foodItem.Price)
    end
    PlaceH->>Pricing: Calculate(subtotal, fulfilmentType, feesOptions)
    PlaceH->>PlaceH: order.SetTotals(tax, deliveryFee, discount=0)
    PlaceH->>DB: orders.AddAsync(order) & payments.AddAsync(Payment.Create)
    PlaceH->>PlaceH: cart.Clear()
    PlaceH->>DB: unitOfWork.SaveChangesAsync (Atomic Commit)
    PlaceH->>DB: orders.ProjectToAsync(PlaceOrderResponse)
    PlaceH-->>OrdCtrl: PlaceOrderResponse
    OrdCtrl-->>SPA: 200 OK (Redirect to /orders/:orderId)
```

#### Detailed Explanation (6.2 — Single-Restaurant Cart, Order Preview, and Order Creation)

- **Adding an item to the cart (`CartController.AddCartItem` ← `AddCartItemCommandHandler`)**: The handler verifies that the item exists, is available, and that the restaurant accepts orders via `IFoodItemRepository.FindForCartAsync`, then fetches the current cart (`ICartRepository.FindForUserAsync`) or creates a new one (`Cart.Create`), and calls `cart.AddItem(CartItemSource, quantity)`. If the customer tries to add an item from a different restaurant, the entity throws a `DomainException` (**BR-02**), which the handler catches and returns `409 Conflict` (`CART_RESTAURANT_MISMATCH`).
- **Fee preview (`CustomerOrdersController.PreviewOrder` ← `PreviewOrderCommandHandler`)**: Reads the customer's cart and checks the restaurant status (`CanAcceptNewOrders`) and the availability of all items (**BR-05**), then calculates the cost via the domain service `OrderPricing.Calculate` (`OrderFeesOptions`: `14%` tax and a delivery fee of `15` for delivery or `0` for pickup) to ensure the preview matches the actual order (**BR-11**).
- **Placing the order (`CustomerOrdersController.PlaceOrder` ← `PlaceOrderCommandHandler`)**: Creates the `Order` entity (initializing the first row in `OrderStatusHistory` with the `Pending` state), copies the items with their current prices into `OrderItem` to freeze the price (**BR-04**), sets the totals (`order.SetTotals`), creates a `Payment` record with the `Pending` state, empties the cart (`cart.Clear()`), then saves all of that in a single commit (`IUnitOfWork.SaveChangesAsync`) and projects the `PlaceOrderResponse`. On the frontend, `src/frontend/src/features/orders/hooks/use-checkout.ts` manages this entire flow.

### 6.3 Order Lifecycle Processing & Customer Cancellation

```mermaid
sequenceDiagram
    actor Customer
    actor Owner as Restaurant Owner
    participant CustCtrl as CustomerOrdersController
    participant OwnerCtrl as OwnerOrdersController
    participant CancelH as CancelOrderCommandHandler
    participant StatusH as UpdateOrderStatusCommandHandler
    participant OrderDom as Order Entity (State Machine)
    participant DB as SQL Server

    Note over Customer,DB: Path A: Customer Cancels Pending Order (BR-07)
    Customer->>CustCtrl: POST /api/v1/orders/{id}/cancel { reason, note }
    CustCtrl->>CancelH: Send(CancelOrderCommand)
    CancelH->>DB: orders.FindWithDetailsAsync(orderId)
    CancelH->>CancelH: Check CustomerId == userId & Status == Pending
    CancelH->>OrderDom: order.Cancel(reason, note, userId)
    OrderDom->>OrderDom: Status = Cancelled + AddStatusHistory(userId, note)
    CancelH->>DB: SaveChangesAsync & GetDetailsAsync
    CancelH-->>CustCtrl: OrderDetailsResponse
    CustCtrl-->>Customer: 200 OK

    Note over Owner,DB: Path B: Owner Transitions Order Status (BR-06, BR-08)
    Owner->>OwnerCtrl: POST /api/v1/restaurants/orders/{id}/status { status, reason }
    OwnerCtrl->>StatusH: Send(UpdateOrderStatusCommand)
    StatusH->>DB: Find restaurant by OwnerId == userId
    StatusH->>DB: orders.FindWithDetailsAsync(orderId) & verify RestaurantId
    alt Status = Accepted
        StatusH->>OrderDom: order.Accept(userId) [Pending -> Accepted]
    else Status = Rejected
        StatusH->>OrderDom: order.Reject(reason, userId) [Pending -> Rejected]
    else Status = Preparing
        StatusH->>OrderDom: order.StartPreparing(userId) [Accepted -> Preparing]
    else Status = Ready
        StatusH->>OrderDom: order.MarkReady(userId) [Preparing -> Ready, Delivery -> Collected]
    else Status = Completed
        StatusH->>OrderDom: order.Complete(userId) [Ready -> Completed, Delivery -> Delivered]
        StatusH->>StatusH: CompleteCashPayment -> CashOnDelivery Payment.MarkCompleted()
    end
    OrderDom->>OrderDom: Append immutable OrderStatusHistory row
    StatusH->>DB: SaveChangesAsync & GetDetailsAsync
    StatusH-->>OwnerCtrl: OrderDetailsResponse
    OwnerCtrl-->>Owner: 200 OK
```

#### Detailed Explanation (6.3 — Order Lifecycle and Customer Cancellation)

- **Customer cancellation (`CustomerOrdersController.CancelOrder` ← `CancelOrderCommandHandler`)**: Verifies that the customer owns the order (**BR-10**) and that its status is still `OrderStatus.Pending` (**BR-07**), then calls `order.Cancel(reason, note, userId)`, which moves the status to `Cancelled` and records a new row in `OrderStatusHistory`.
- **Owner processing (`OwnerOrdersController.UpdateOrderStatus` ← `UpdateOrderStatusCommandHandler`)**: Resolves the owner's restaurant via `r.OwnerId == userId` (**BR-03**), verifies that the order belongs to the restaurant, then executes the strict state machine in `Order` (**BR-06, BR-08**): `Accept` (`Pending → Accepted`), `Reject` (`Pending → Rejected`), `StartPreparing` (`Accepted → Preparing`), `MarkReady` (`Preparing → Ready`, switching `DeliveryStatus` to `Collected` for delivery orders), and `Complete` (`Ready → Completed`, switching `DeliveryStatus` to `Delivered` and automatically closing the `CashOnDelivery` cash payment via `CompleteCashPayment`).

### 6.4 Restaurant Application Submission & Admin Approval Transaction

```mermaid
sequenceDiagram
    actor Applicant as Customer (Applicant)
    actor Admin as Administrator
    participant AppCtrl as MyRestaurantApplicationsController
    participant ApplyH as ApplyApplicationCommandHandler
    participant RevCtrl as RestaurantApplicationReviewController
    participant RevH as UpdateApplicationStatusCommandHandler
    participant UoW as UnitOfWork (DB Transaction)
    participant Identity as UserManager (AppUser)
    participant DB as SQL Server

    Applicant->>AppCtrl: POST /api/v1/restaurants/apply
    AppCtrl->>ApplyH: Send(ApplyApplicationCommand)
    ApplyH->>DB: Check no PendingApproval app & user doesn't own a Restaurant
    ApplyH->>DB: Add RestaurantApplication (PendingApproval) & SaveChanges
    ApplyH-->>AppCtrl: 200 OK (ApplicationResponse)

    Admin->>RevCtrl: POST /api/v1/admin/restaurant-applications/{id}/status { status, reason }
    RevCtrl->>RevH: Send(UpdateApplicationStatusCommand)
    RevH->>DB: FindWithApplicantAsync(applicationId)
    alt Status == Approved
        RevH->>RevH: application.Approve(adminId)
        RevH->>UoW: BeginTransactionAsync()
        RevH->>DB: SaveChangesAsync (Application Approved)
        RevH->>RevH: Restaurant.FromApprovedApplication(application)
        RevH->>DB: restaurants.AddAsync(restaurant) & application.LinkRestaurant(restaurant.Id)
        RevH->>DB: SaveChangesAsync
        RevH->>Identity: AddToRoleAsync(applicant, Roles.Restaurant)
        alt Role Assignment Fails
            RevH->>UoW: RollbackTransactionAsync()
            RevH-->>RevCtrl: 500 ROLE_ASSIGNMENT_FAILED
        else Success
            RevH->>UoW: CommitTransactionAsync()
            RevH-->>RevCtrl: 200 OK (ApplicationResponse with RestaurantId)
        end
    else Status == Rejected
        RevH->>RevH: application.Reject(reason, adminId)
        RevH->>UoW: BeginTransactionAsync -> SaveChanges -> CommitTransactionAsync
        RevH-->>RevCtrl: 200 OK (Rejected ApplicationResponse)
    end
```

#### Detailed Explanation (6.4 — Submitting a Restaurant Application and Administrator Approval)

- **Submitting the application (`MyRestaurantApplicationsController.ApplyForRestaurant` ← `ApplyApplicationCommandHandler`)**: Ensures there is no previous application in the `PendingApproval` state and that the user does not already own a restaurant (**BR-03**), then creates a `RestaurantApplication` in the `PendingApproval` state and saves it.
- **Administrator review (`RestaurantApplicationReviewController.UpdateApplicationStatus` ← `UpdateApplicationStatusCommandHandler`)**: On approval (`Approved`), `IUnitOfWork` opens an explicit database transaction (`BeginTransactionAsync`) to guarantee atomicity (**NFR-06**): it executes `application.Approve(adminId)`, then creates the `Restaurant.FromApprovedApplication(application)` entity and links it to the application (`LinkApprovedApplication`), then grants the applicant the `Roles.Restaurant` role via `UserManager.AddToRoleAsync`. If the role assignment fails, everything is rolled back (`RollbackTransactionAsync`); on rejection, the `Rejected` state is saved with the mandatory rejection reason.

### 6.5 Menu Item Image Upload (Cloudinary Integration)

```mermaid
sequenceDiagram
    actor Owner as Restaurant Owner
    participant MenuCtrl as MyRestaurantMenuController
    participant Val as UploadMenuItemImageCommandValidator
    participant Handler as UploadMenuItemImageCommandHandler
    participant CLD as CloudinaryFileStorage
    participant Item as FoodItem Entity
    participant DB as SQL Server

    Owner->>MenuCtrl: POST /api/v1/restaurants/me/menu/items/{id}/image (multipart/form-data)
    MenuCtrl->>Val: ValidationBehavior runs ImageUploadRules (size/type)
    alt Invalid Image
        Val-->>MenuCtrl: Throw ValidationException -> 400 ProblemDetails
    else Valid Image
        Val->>Handler: Next()
        Handler->>DB: Verify Restaurant (OwnerId == userId) & FoodItem ownership
        Handler->>CLD: UploadAsync(FileDto)
        CLD-->>Handler: StoredFile(SecureUrl, PublicId)
        Handler->>Item: item.SetImage(url, publicId)
        Handler->>DB: SaveChangesAsync (AuditableEntityInterceptor stamps ModifiedBy/LastModifiedAt)
        opt Previous Image Existed
            Handler->>CLD: DeleteAsync(previousImagePublicId)
        end
        Handler->>DB: ProjectToAsync(MenuItemResponse)
        Handler-->>MenuCtrl: 200 OK (MenuItemResponse)
    end
```

#### Detailed Explanation (6.5 — Uploading a Menu Item Image via Cloudinary)

- **Validation and upload (`MyRestaurantMenuController.UploadMenuItemImage` ← `UploadMenuItemImageCommandHandler`)**: Before entering the handler, `UploadMenuItemImageCommandValidator` verifies the image size and type according to `ImageUploadRules` via `ValidationBehavior`. Inside the handler, ownership of the restaurant and the item is verified (`i.FoodType.RestaurantId == restaurant.Id`), then the file is uploaded via `IFileStorage.UploadAsync` (`CloudinaryFileStorage`), and the item is updated (`item.SetImage(stored.Url, stored.StorageId)`). On save, `AuditableEntityInterceptor` stamps the `LastModifiedAt` and `ModifiedBy` fields, and after a successful save the old image, if any, is deleted from Cloudinary via `fileStorage.DeleteAsync`.

---

## 7. Activity Diagram

```mermaid
flowchart TD
    Start(["Start: User Visits Sofra"]) --> AuthCheck{"Is User\nAuthenticated?"}

    AuthCheck -->|No: Guest| Browse["Browse / Search Approved Restaurants\n& View Available Menus"]
    Browse --> WantOrder{"Proceed to Order\nor Apply?"}
    WantOrder -->|Register| Reg["Register Email & Password\n(Receive 6-digit OTP via Hangfire/SMTP)"]
    Reg --> VerifyOTP["Verify Email OTP\n(EmailConfirmed = true)"]
    VerifyOTP --> Login["Login -> Receive JWT (15m) + Refresh Token (7d)\n+ ProfileSync Fetches Roles"]
    WantOrder -->|Login| Login

    AuthCheck -->|Yes| RoleCheck{"Check User Role\n(RoleHome)"}

    RoleCheck -->|Customer| CustBrowse["Browse Restaurants & Select FoodItem"]
    CustBrowse --> AddCart{"Cart Empty or\nSame Restaurant?"}
    AddCart -->|Different Restaurant| ClearPrompt["409 CART_RESTAURANT_MISMATCH\nClear Cart First"]
    ClearPrompt --> CustBrowse
    AddCart -->|Yes & Item Available| CartAdded["Item Added to Cart"]
    CartAdded --> Checkout["Checkout: Choose Pickup/Delivery\n& CashOnDelivery/OnlinePayment"]
    Checkout --> Preview["Preview Charges\n(Subtotal + 14% Tax + DeliveryFee)"]
    Preview --> PlaceOrder["Place Order:\nSnapshot Prices, Create Pending Payment,\nClear Cart, Log StatusHistory (Pending)"]

    PlaceOrder --> CustCancel{"Customer Cancels\nWhile Pending?"}
    CustCancel -->|Yes| Cancelled(["Order: Cancelled (Terminal)"])
    CustCancel -->|No| OwnerDecision{"Owner Decision\non Pending Order"}

    OwnerDecision -->|Reject| Rejected(["Order: Rejected (Terminal)"])
    OwnerDecision -->|Accept| Accepted["Order: Accepted"]
    Accepted --> Preparing["Owner Starts Preparing\n(Order: Preparing)"]
    Preparing --> Ready["Owner Marks Ready\n(Order: Ready | Delivery: Collected)"]
    Ready --> Completed["Owner Completes Order\n(Order: Completed | Delivery: Delivered\nCash Payment -> Completed)"]
    Completed --> EndCust(["End Order Flow"])

    RoleCheck -->|Customer Applies| ApplyRest["Submit RestaurantApplication\n(Status: PendingApproval)"]
    ApplyRest --> AdminRev{"Admin Reviews\nApplication"}
    AdminRev -->|Reject + Reason| AppRejected(["Application: Rejected"])
    AdminRev -->|Approve| CreateRest["Transaction: Create Restaurant,\nLink Application, Grant 'Restaurant' Role"]
    CreateRest --> OwnerMgmt["Owner Manages Storefront, Menu Types/Items,\nImages (Cloudinary), AcceptingOrders & Orders"]

    RoleCheck -->|Restaurant Owner| OwnerMgmt

    RoleCheck -->|Administrator| AdminOps["Admin Console:\nReview Applications, Suspend/Reinstate Restaurants,\nLock/Unlock Accounts, Manage Categories,\nInspect Orders, Payments & Dashboard"]
    AdminOps --> SuspendCheck{"Suspend\nRestaurant?"}
    SuspendCheck -->|Yes| Suspended["Status = Suspended,\nIsAcceptingOrders = false (Hidden from Discovery)"]
    SuspendCheck -->|Reinstate| Reinstated["Status = Approved, IsAcceptingOrders = true"]
```

### Detailed Explanation (Activity Diagram)

The activity diagram describes the complete workflow journey across the different roles within the **Sofra** platform:

1. **Onboarding and authentication flow**: The visitor starts by browsing only the approved restaurants and available menus. When they want to order or apply, they move on to registration and email confirmation via an OTP code sent in the background before being allowed to log in. Once authenticated, the `RoleHome` component routes the user to their appropriate interface (`Customer`, `Restaurant`, or `Administrator`).
2. **Shopping and ordering flow (customer)**:
   - When an item is added to the cart, the single-restaurant rule (**BR-02**) and the item availability (**BR-05**) are checked. If there is a restaurant conflict, the customer is asked to empty the cart first.
   - On the checkout page (`CheckoutPage`), the customer chooses the fulfillment method (`Pickup` or `Delivery` with a mandatory address) and the payment method (`CashOnDelivery` or `OnlinePayment`), and reviews the exact calculation via the `/orders/preview` endpoint before final confirmation via `/orders`.
   - When the order is created, prices are frozen, a `Payment` record is created with the `Pending` state, the cart is emptied, and the `OrderStatusHistory` tracking log starts with the `Pending` state.
3. **Order processing flow (owner and customer)**:
   - The customer can cancel only while the order is `Pending` (**BR-07**).
   - The restaurant owner decides to accept or reject the order, then moves it through the strict sequential stages: `Accepted ← Preparing ← Ready ← Completed`, with `DeliveryStatus` automatically updated for delivery orders and the cash payment completed upon completion.
4. **Restaurant onboarding and administrative oversight flow**:
   - The customer applies to open a restaurant, and the administrator reviews it and either approves it (which creates the restaurant and grants the `Restaurant` role) or rejects it with a reason.
   - The administrator monitors the entire platform and can suspend any restaurant (`Suspend`) to hide it and prevent it from receiving orders (**BR-09**) or reinstate it (`Reinstate`), as well as lock violating accounts and manage the food categories.

---

## 8. Class Diagram

```mermaid
classDiagram
    class Entity {
        +Guid Id
    }

    class AuditableEntity {
        +DateTimeOffset CreatedAt
        +DateTimeOffset? LastModifiedAt
        +Guid? ModifiedBy
    }

    class AggregateRoot {
        -List~IDomainEvent~ _domainEvents
        +IReadOnlyCollection~IDomainEvent~ DomainEvents
        #RaiseDomainEvent(IDomainEvent) void
        +ClearDomainEvents() void
    }

    Entity <|-- AuditableEntity
    Entity <|-- AggregateRoot

    class AppUser {
        +Guid Id
        +string Email
        +bool EmailConfirmed
        +string? PhoneNumber
        +bool LockoutEnabled
        +DateTimeOffset? LockoutEnd
    }

    class AppRole {
        +Guid Id
        +string Name
    }

    class Restaurant {
        +string Name
        +string Address
        +string Phone
        +string Description
        +RestaurantStatus Status
        +Guid OwnerId
        +bool IsAcceptingOrders
        +string? ImageUrl
        +string? ImagePublicId
        +bool CanAcceptNewOrders
        +FromApprovedApplication(RestaurantApplication)$ Restaurant
        +LinkApprovedApplication(RestaurantApplication) void
        +UpdateInfo(string, string, string, string) void
        +SetAcceptingOrders(bool) void
        +SetImage(string, string?) void
        +ClearImage() void
        +Suspend() void
        +Reinstate() void
    }

    class RestaurantApplication {
        +Guid ApplicantId
        +string RestaurantName
        +string Address
        +string Phone
        +string Description
        +string? Documents
        +RestaurantStatus Status
        +string? RejectionReason
        +DateTime? ReviewedAt
        +Guid? ReviewedByUserId
        +Guid? RestaurantId
        +DateTime CreatedAt
        +Create(Guid, string, string, string, string, string?)$ RestaurantApplication
        +Approve(Guid) void
        +Reject(string, Guid) void
        +LinkRestaurant(Guid) void
    }

    class FoodCategory {
        +string Name
        +string? Description
        +Create(string, string?)$ FoodCategory
        +UpdateInfo(string, string?) void
    }

    class FoodType {
        +string Name
        +string? Description
        +Guid FoodCategoryId
        +Guid RestaurantId
        +Create(Guid, Guid, string, string?)$ FoodType
        +UpdateInfo(string, string?) void
    }

    class FoodItem {
        +string Name
        +string Description
        +decimal Price
        +string? ImageUrl
        +string? ImagePublicId
        +FoodAvailability Availability
        +Guid FoodTypeId
        +bool IsAvailable
        +Create(Guid, string, string, decimal, FoodAvailability)$ FoodItem
        +UpdateInfo(string, string, decimal) void
        +MakeAvailable() void
        +MakeUnavailable() void
        +SetImage(string, string?) void
        +ClearImage() void
    }

    class Cart {
        +Guid UserId
        +Guid? RestaurantId
        +bool IsEmpty
        +Create(Guid, Guid)$ Cart
        +AddItem(CartItemSource, int) CartItem
        +RemoveItem(Guid) void
        +UpdateItemQuantity(Guid, int) void
        +Clear() void
        +CalculateSubtotal() decimal
    }

    class CartItem {
        +Guid CartId
        +Guid FoodItemId
        +int Quantity
        ~Create(Guid, Guid, int)$ CartItem
        ~SetQuantity(int) void
    }

    class Order {
        +Guid CustomerId
        +Guid RestaurantId
        +FulfilmentType FulfilmentType
        +PaymentMethod PaymentMethod
        +OrderStatus Status
        +DeliveryStatus DeliveryStatus
        +decimal Subtotal
        +decimal Tax
        +decimal DeliveryFee
        +decimal Discount
        +decimal Total
        +string? DeliveryAddress
        +DateTime CreatedAt
        +DateTime? CompletedAt
        +Create(Guid, Guid, FulfilmentType, PaymentMethod, string?)$ Order
        +AddItem(Guid, int, decimal) OrderItem
        +RemoveItem(Guid) void
        +CalculateSubtotal() decimal
        +SetTotals(decimal, decimal, decimal) void
        +Accept(Guid) void
        +StartPreparing(Guid) void
        +MarkReady(Guid) void
        +Complete(Guid) void
        +Reject(string?, Guid) void
        +Cancel(OrderCancellationReason, string?, Guid) void
    }

    class OrderItem {
        +Guid OrderId
        +Guid FoodItemId
        +int Quantity
        +decimal Price
        +decimal LineTotal
        ~Create(Guid, Guid, int, decimal)$ OrderItem
        ~SetQuantity(int) void
    }

    class OrderStatusHistory {
        +Guid OrderId
        +OrderStatus Status
        +Guid? ChangedByUserId
        +string? Reason
        +DateTime ChangedAt
        ~Create(Guid, OrderStatus, Guid, string?)$ OrderStatusHistory
    }

    class Payment {
        +Guid OrderId
        +decimal Amount
        +PaymentMethod PaymentMethod
        +PaymentStatus Status
        +string? Metadata
        +DateTime? PaidAt
        +Create(Guid, decimal, PaymentMethod)$ Payment
        +MarkCompleted(string?) void
        +MarkFailed() void
        +Refund() void
        +Cancel() void
    }

    class Transaction {
        +Guid? OrderId
        +Guid? PaymentId
        +TransactionType Type
        +decimal Amount
        +string? Description
        +string? ReferenceNumber
        +TransactionStatus Status
        +Guid? RestaurantId
        +DateTime CreatedAt
        +Create(TransactionType, decimal, Guid?, Guid?, Guid?, string?, string?)$ Transaction
        +MarkFailed() void
        +Reverse() void
    }

    class EmailOtp {
        +Guid UserId
        +OtpPurpose Purpose
        +string CodeHash
        +DateTime ExpiresAt
        +DateTime? UsedAt
        +DateTime CreatedAt
        +GenerateCode()$ string
        +Create(Guid, OtpPurpose, string, DateTime?)$ EmailOtp
        +MarkUsed() void
        +Hash(string)$ string
    }

    class RefreshToken {
        +Guid UserId
        +string Token
        +DateTime ExpiresAt
        +DateTime? RevokedAt
        +DateTime CreatedAt
        +Create(Guid, string, DateTime)$ RefreshToken
        +Revoke() void
    }

    class OrderPricing {
        <<static domain service>>
        +Calculate(decimal, FulfilmentType, OrderFeesOptions)$ OrderCharges
    }

    class IRepository~T~ {
        <<interface>>
        +FindAsync(Guid, CancellationToken) Task~T~
        +ProjectToAsync~TDto~(Expression, CancellationToken) Task~TDto~
        +AddAsync(T, CancellationToken) Task
        +Delete(T) void
    }

    class IOrderRepository {
        <<interface>>
        +FindWithDetailsAsync(Guid, CancellationToken) Task~Order~
        +GetDetailsAsync(Guid, CancellationToken) Task~OrderDetailsResponse~
        +ListForCustomerAsync(...) Task~PagedResult~
        +ListForRestaurantAsync(...) Task~PagedResult~
        +ListForAdminAsync(...) Task~PagedResult~
        +GetRestaurantSalesSummaryAsync(Guid, CancellationToken) Task~OrderSalesSummary~
        +GetPlatformSalesSummaryAsync(CancellationToken) Task~OrderSalesSummary~
    }

    class IUnitOfWork {
        <<interface>>
        +SaveChangesAsync(CancellationToken) Task~int~
        +BeginTransactionAsync(CancellationToken) Task
        +CommitTransactionAsync(CancellationToken) Task
        +RollbackTransactionAsync(CancellationToken) Task
    }

    AuditableEntity <|-- Restaurant
    AuditableEntity <|-- FoodCategory
    AuditableEntity <|-- FoodType
    AuditableEntity <|-- FoodItem
    Entity <|-- RestaurantApplication
    Entity <|-- Cart
    Entity <|-- CartItem
    Entity <|-- Order
    Entity <|-- OrderItem
    Entity <|-- OrderStatusHistory
    Entity <|-- Payment
    Entity <|-- Transaction
    Entity <|-- EmailOtp
    Entity <|-- RefreshToken

    IRepository~T~ <|-- IOrderRepository
    Restaurant "1" *-- "*" FoodType
    FoodCategory "1" o-- "*" FoodType
    FoodType "1" *-- "*" FoodItem
    Cart "1" *-- "*" CartItem
    Order "1" *-- "*" OrderItem
    Order "1" *-- "*" OrderStatusHistory
    Order "1" o-- "*" Payment
    Payment "1" o-- "*" Transaction
    Order ..> OrderPricing : uses at checkout
```

### Detailed Explanation (Class Diagram)

The class diagram shows the rich domain design (`Rich Domain Model`) and the core interfaces in the application layer as they are actually written:

1. **Core inheritance (`src/Sofra.Domain/Common`)**:
   - `Entity`: Provides `Guid Id`. Inherited by the operational entities such as `Order`, `OrderItem`, `OrderStatusHistory`, `Cart`, `CartItem`, `Payment`, `Transaction`, `RestaurantApplication`, `EmailOtp`, `RefreshToken`.
   - `AuditableEntity`: Inherits `Entity` and adds `CreatedAt`, `LastModifiedAt`, `ModifiedBy`, and is inherited by only the four catalog entities: `FoodCategory`, `FoodType`, `FoodItem`, `Restaurant`.
   - `AggregateRoot`: Provides a `_domainEvents` list ready for future use.

2. **Behavior-rich entities (`src/Sofra.Domain/Entities`)**:
   - **`Order`**: Enforces all transition and protection rules through its methods (`Accept`, `StartPreparing`, `MarkReady`, `Complete`, `Reject`, `Cancel`, `SetTotals`, `AddItem`), and automatically calls `AddStatusHistory` on creation and on every status transition.
   - **`Cart` and `CartItem`**: Have `internal` access on `CartItem.Create` and `SetQuantity` so that cart items can be modified only through the `Cart` root, which verifies `EnsureSameRestaurant` and `IsAvailable`.
   - **`Restaurant` and `RestaurantApplication`**: A `Restaurant` is created only via `FromApprovedApplication` after calling `application.Approve(adminId)`, then the two are linked via `LinkApprovedApplication`.
   - **`Payment` and `Transaction`**: Govern the financial lifecycle (`MarkCompleted`, `MarkFailed`, `Refund`, `Cancel` for payment, and `MarkFailed`, `Reverse` for the `Transaction` ledger).
   - **`EmailOtp` and `RefreshToken`**: Provide generation of six-digit codes and their hashing (`SHA256`), and checking for expiry (`IsActive`) and revocation (`MarkUsed`, `Revoke`).

3. **Domain service and application interfaces**:
   - **`OrderPricing`** (`src/Sofra.Domain/Services/OrderPricing.cs`): A static (`static`) domain service that calculates `OrderCharges(Tax, DeliveryFee, Total)` based on `OrderFeesOptions`.
   - **Repository and unit-of-work interfaces (`src/Sofra.Application/Common/Interfaces`)**: Such as `IRepository<T>`, `IOrderRepository`, and `IUnitOfWork`, which separate the handler logic in `Application` from the `EF Core` details in `Infrastructure`.

---

## 9. Deployment Diagram

```mermaid
flowchart TB
    subgraph ClientNode["Client Environment — User Web Browser"]
        Browser["Modern Web Browser\nHTML5 / CSS3 / JS\nLocalStorage (sofra.auth Zustand persist)"]
    end

    subgraph FrontendHost["Frontend Runtime Node"]
        ViteDev["Dev: Vite Dev Server\nhttp://localhost:5173\nProxies /api -> https://localhost:7265"]
        StaticProd["Prod: Static SPA Host / CDN\nBuilt Assets (tsc -b && vite build)\nVITE_API_BASE_URL -> API Origin"]
    end

    subgraph BackendHost["Backend API & Worker Node — .NET 10 Runtime"]
        Kestrel["Sofra.Api (ASP.NET Core Kestrel)\nDev: https://localhost:7265 | http://localhost:5183\nAPI: /api/v1/* | Docs (Dev): /scalar/v1, /openapi/v1.json\nHangfire Dashboard: /hangfire"]
        Startup["Startup Hosted Services (Sequential):\n1. ApplyMigrationsHostedService\n2. RolesSeedingService\n3. AdminSeedingService"]
        HFServer["Embedded Hangfire Server\nWorkerCount = 2\nQueues: critical, normal, low"]
        Secrets["Configuration & Secrets:\nappsettings.json / Development.json\ndotnet user-secrets (Dev) / Env Vars (Prod)"]
    end

    subgraph DataNode["Database Server Node"]
        SQLServer[("SQL Server Instance\nDatabase: Sofra (DefaultConnection)\n(SofraTests for Integration Tests)\nApp Tables + ASP.NET Identity + Hangfire Storage")]
    end

    subgraph CloudNodes["External Cloud Services"]
        Gmail["Gmail SMTP Server\nsmtp.gmail.com:587 (StartTLS)"]
        Cloudinary["Cloudinary Cloud Storage\nFolder: sofra"]
    end

    subgraph CINode["CI/CD Node — GitHub Actions"]
        Runner["ubuntu-latest (.github/workflows/ci.yml)\n.NET 10.0.x -> dotnet restore -> build -> test"]
    end

    Browser -->|HTTP/HTTPS| ViteDev
    Browser -->|HTTPS| StaticProd
    ViteDev -->|Proxy /api| Kestrel
    StaticProd -->|CORS + HTTPS /api/v1| Kestrel

    Kestrel --> Startup
    Kestrel --> HFServer
    Secrets -.->|Injects Config| Kestrel
    Secrets -.->|Injects Credentials| HFServer

    Kestrel -->|EF Core 10 TCP/TDS| SQLServer
    Startup -->|Migrate & Seed| SQLServer
    HFServer -->|Poll & Enqueue Jobs| SQLServer

    HFServer -->|MailKit SMTP 587| Gmail
    Kestrel -->|CloudinaryDotNet HTTPS| Cloudinary
    Runner -.->|CI Build & Test| Kestrel
```

### Detailed Explanation (Deployment Diagram)

The Deployment Diagram shows the actual runtime environments, connection settings, and ports as documented in the code:

1. **Client and browser environment**:
   - The application runs in the user's browser and stores the session data (`accessToken`, `refreshToken`, `user`) locally in `localStorage` under the key `sofra.auth` via `Zustand persist`.

2. **Frontend node (`Frontend Runtime`)**:
   - **In the development environment**: The **Vite** server runs on port `http://localhost:5173` (`src/frontend/vite.config.ts`) and automatically forwards all `/api` requests to `https://localhost:7265` with `secure: false` to bypass the self-signed development certificate and CORS issues.
   - **In the production environment**: Static files are built via `npm run build` (`tsc -b && vite build`) and `VITE_API_BASE_URL` (as in `src/frontend/.env.example`) is pointed to the deployed API address, with the CORS policy allowed in `Program.cs`.

3. **Backend node (`Sofra.Api` & `Hangfire`)**:
   - The **.NET 10 Web API** application runs via Kestrel on `https://localhost:7265` and `http://localhost:5183` (`launchSettings.json`).
   - At startup, three hosted services run in the order specified in `Sofra.Infrastructure/DI.cs`:
     1. `ApplyMigrationsHostedService`: Automatically applies EF Core migrations (`MigrateAsync`).
     2. `RolesSeedingService`: Seeds the three roles (`Customer`, `Restaurant`, `Administrator`).
     3. `AdminSeedingService`: Creates the default administrator account (`admin@sofra.test`) from the configuration.
   - The **Hangfire** server runs embedded inside the API process itself with a maximum of two workers (`WorkerCount = 2`) and its dashboard is available at the `/hangfire` path, while the `Scalar` documentation interface is available at `/scalar/v1` in the development environment only.
   - **Secrets management**: `appsettings.json` contains the reference values, the fee settings (`OrderFees: TaxRate=0.14, DeliveryFee=15.0`), and the JWT settings, while the `Smtp`, `Cloudinary`, and `Admin:Password` secrets are kept in `dotnet user-secrets` (`UserSecretsId: 60487080-cbb1-433f-b18d-2cf4b5bcd39f`) during development or in environment variables in production.

4. **Database, cloud services, and CI node**:
   - **SQL Server**: Hosts the `Sofra` database (or `SofraTests` in the `Sofra.ApplicationTests` integration tests and `appsettings.Testing.json`) and combines the business tables, Identity tables, and Hangfire tables.
   - **Cloud services**: The `smtp.gmail.com:587` server for sending verification and recovery emails, and the `Cloudinary` service (the `sofra` folder) for hosting restaurant and dish images.
   - **Continuous integration (`ci.yml`)**: Runs on `ubuntu-latest` using `.NET 10.0.x` to run `dotnet restore` then `dotnet build` then `dotnet test` on every push or pull request on the `master` branch.
