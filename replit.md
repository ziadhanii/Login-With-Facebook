# Facebook Authentication System

## Overview

A complete full-stack Facebook Login authentication system consisting of three separate projects:

1. **Backend** — ASP.NET Core 8 Web API (`backend/`)
2. **Flutter App** — Mobile app (`flutter-app/`)
3. **Angular App** — Web frontend (`angular-app/`)

## Architecture

- Authentication is Facebook Login **only** (no email/password)
- Backend validates Facebook tokens via the Facebook Graph API
- Backend issues JWTs for all subsequent authenticated requests
- SQLite database via Entity Framework Core (auto-created on first run)

## Project Structure

```
/
├── README.md                          # Master setup guide
├── backend/
│   ├── FacebookAuthApi.sln
│   └── FacebookAuthApi/
│       ├── FacebookAuthApi.csproj     # .NET 8, EF Core SQLite, JWT Bearer
│       ├── Program.cs                 # DI setup, middleware, CORS, DB init
│       ├── appsettings.json           # JWT config, DB connection string
│       ├── Controllers/
│       │   ├── AuthController.cs      # POST /api/auth/facebook
│       │   └── UserController.cs      # GET /api/me (protected)
│       ├── Services/
│       │   ├── FacebookService.cs     # Calls Facebook Graph API
│       │   ├── JwtService.cs          # Generates signed JWTs
│       │   └── UserService.cs         # Business logic
│       ├── Repositories/
│       │   └── UserRepository.cs      # EF Core DB operations
│       ├── Models/
│       │   ├── User.cs
│       │   ├── FacebookUserInfo.cs
│       │   └── AuthResponse.cs
│       └── Data/
│           └── AppDbContext.cs        # EF Core + SQLite context
├── flutter-app/
│   ├── pubspec.yaml                   # flutter_facebook_auth, http, secure_storage
│   └── lib/
│       ├── main.dart                  # Entry point, splash/auth check
│       ├── models/user_model.dart
│       ├── screens/
│       │   ├── login_screen.dart      # Facebook login button
│       │   └── home_screen.dart       # Show user info + logout
│       └── services/
│           ├── auth_service.dart      # Facebook SDK + token storage
│           └── api_service.dart       # HTTP calls to backend
└── angular-app/
    ├── package.json                   # Angular 17
    ├── angular.json
    ├── tsconfig.json
    └── src/
        ├── index.html                 # Loads Facebook JS SDK
        ├── main.ts
        ├── styles.css
        ├── environments/
        │   ├── environment.ts         # apiUrl + facebookAppId (dev)
        │   └── environment.prod.ts
        └── app/
            ├── app.module.ts          # Registers interceptor
            ├── app-routing.module.ts  # /login, /home (guarded)
            ├── app.component.ts
            ├── models/user.model.ts
            ├── services/
            │   ├── auth.service.ts    # FB SDK login, JWT localStorage
            │   └── api.service.ts     # GET /api/me
            ├── interceptors/
            │   └── auth.interceptor.ts # Auto-attaches JWT header
            ├── guards/
            │   └── auth.guard.ts      # Protects /home
            └── components/
                ├── login/             # Login page
                └── home/              # User data display
```

## Key Configuration Points

### Backend
- `appsettings.json` → set `Jwt:Secret` (min 32 chars), run with `dotnet run`
- Database: SQLite file `app.db` auto-created on first run

### Angular
- `src/environments/environment.ts` → `apiUrl` and `facebookAppId`
- `src/index.html` → Facebook App ID in SDK init

### Flutter
- `lib/services/api_service.dart` → `baseUrl` pointing to backend
- `android/` and `ios/` platform files → Facebook App ID and Client Token

## Dependencies

### Backend (.NET)
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.EntityFrameworkCore.Sqlite`
- `System.IdentityModel.Tokens.Jwt`

### Flutter
- `flutter_facebook_auth`
- `http`
- `flutter_secure_storage`

### Angular
- `@angular/common/http` (HttpClient + interceptors)
- Facebook JS SDK (loaded via CDN in index.html)
