# CarbonDating

**CarbonDating is a senior-focused dating application built to help older adults create connections and discover companionship.** The project is in early development, with account registration, login, JWT-based authentication, and a basic member-list interface in place.

## Overview

Dating should not have an age limit. CarbonDating is being developed with older adults in mind, with the goal of providing a straightforward place to create a profile and connect with other members. The current version establishes the authentication and member-management foundation; richer dating and discovery experiences can be built on top of it.

## Current features

- Account registration with display name, email, and password.
- Login using registered account credentials.
- Password hashing with a per-user salt.
- JSON Web Token (JWT) generation for authenticated sessions.
- Member-list retrieval from the API and display in the Angular client.
- Authenticated lookup of an individual member by ID.

> **Development status:** This is a work in progress. The current client is a basic member-list view, not yet a complete dating experience. Profile preferences, matching, messaging, and age-specific verification are not currently implemented.

## Technology stack

| Layer | Technologies |
| --- | --- |
| Frontend | Angular, TypeScript, RxJS |
| UI styling | Tailwind CSS, DaisyUI |
| Backend API | ASP.NET Core, .NET 10 |
| Data access | Entity Framework Core |
| Database | SQLite |
| Authentication | JWT Bearer authentication |
| API development | Postman workspace |

## Architecture

CarbonDating follows a client-server architecture. The Angular application communicates with an ASP.NET Core REST API over HTTP. The API handles account operations, authentication, and data access, while Entity Framework Core connects the backend to the SQLite database.

```text
┌──────────────────────────────────────┐
│          Angular Client              │
│       TypeScript · RxJS              │
│                                      │
│  Registration / Login / Member List  │
└──────────────────┬───────────────────┘
                   │ HTTP / REST
                   ▼
┌──────────────────────────────────────┐
│          ASP.NET Core API            │
│                                      │
│  AccountController                   │
│    ├── Register                      │
│    └── Login                         │
│                                      │
│  MembersController                   │
│    ├── Get members                   │
│    └── Get member by ID [JWT]        │
│                                      │
│  TokenService · JWT Bearer Auth      │
└──────────────────┬───────────────────┘
                   │ Entity Framework Core
                   ▼
┌──────────────────────────────────────┐
│             SQLite                   │
│          AppDbContext                │
│             Users                    │
└──────────────────────────────────────┘
```

### Component responsibilities

- **Angular client (`client/`)** – bootstraps the application, makes HTTP requests to the API, and renders the member list.
- **Controllers (`API/Controllers/`)** – expose REST endpoints for registration, login, and member retrieval.
- **DTOs (`API/DTOs/`)** – define the data accepted by account endpoints and the user data returned to the client.
- **Token service (`API/Services/`)** – creates signed JWT access tokens containing the user's identity and email claims.
- **Data layer (`API/Data/`)** – `AppDbContext` exposes the user collection through Entity Framework Core.
- **Database** – SQLite stores registered user records, including password hash and salt values.

## API endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/account/register` | Create a new account |
| POST | `/api/account/login` | Authenticate and receive a JWT |
| GET | `/api/members` | Retrieve the member list |
| GET | `/api/members/{id}` | Retrieve a member by ID (JWT required) |

## Run locally

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- Git

### 1. Configure the API

Set the following values using .NET user-secrets or another local configuration method. Do not commit real credentials or signing keys.

- `ConnectionStrings:DefaultConnection` – SQLite connection string.
- `TokenKey` – a strong secret key for signing JWTs (the application checks that it is longer than 64 characters).

### 2. Start the API

From the repository root:

```bash
dotnet run --project API --launch-profile https
```

The Angular client is currently configured to call the API at `https://localhost:5001`. If your API uses a different HTTPS port, update the API URL in `client/src/app/app.ts`.

### 3. Start the Angular client

In a separate terminal:

```bash
cd client
npm ci
npm start
```

The client development server is configured to use HTTPS on port 4200.

## Repository structure

```text
CarbonDating/
├── API/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Entities/
│   ├── Interfaces/
│   └── Services/
├── client/
│   └── src/
│       └── app/
├── postman/
└── README.md
```

## Security and next steps

Before using real member data or deploying publicly, review the member-list endpoint so it returns a safe public-profile DTO rather than database entities, and add stronger validation and authorization rules. Configure production secrets securely. A senior-focused release should also consider privacy, accessibility, abuse prevention, and appropriate safeguards for older users.

---

Built as an ongoing project to make meaningful connections more accessible to older adults.
