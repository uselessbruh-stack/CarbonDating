# CarbonDating

CarbonDating is a dating app in development. The ASP.NET Core API handles account registration, sign-in, and member lookup. The Angular client currently fetches the member list and displays it on the home page.

![CarbonDating member list preview](./preview.png)

## How the pieces fit together

- [API](./API) uses .NET 10, Entity Framework Core, and SQLite to store member accounts. The [account controller](./API/Controllers/AccountController.cs) handles registration and sign-in, and the token service issues JSON Web Tokens.
- [Client](./client) uses Angular and TypeScript. The [app component](./client/src/app/app.ts) requests the member list when the page loads.
- [Postman](./postman) contains workspace configuration for API development.

## API routes

| Method | Path | Purpose |
| --- | --- | --- |
| POST | `/api/account/register` | Register an account |
| POST | `/api/account/login` | Sign in and receive an access token |
| GET | `/api/members` | List members |
| GET | `/api/members/{id}` | Look up a member by ID with a bearer token |

## Local development

Use the .NET 10 SDK, Node.js, and npm. Configure `ConnectionStrings:DefaultConnection` for SQLite and `TokenKey` for signing tokens in the API’s development environment. Keep credentials outside version control.

Start the API from the repository root.

```sh
dotnet run --project API --launch-profile https
```

In another terminal, start the Angular client.

```sh
cd client
npm ci
npm start
```

The client expects the API at `https://localhost:5001`. If the API starts on another port, update the URL in [app.ts](./client/src/app/app.ts) to match.
