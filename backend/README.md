# Facebook Auth - .NET Backend API

ASP.NET Core Web API with Facebook Login and JWT authentication, on EF Core with SQLite.

## Project Structure

```
FacebookAuthApi/
├── Controllers/
│   ├── AuthController.cs    # POST /api/auth/facebook
│   └── UserController.cs    # GET /api/me
├── Services/
│   ├── FacebookService.cs   # Validates token via Facebook Graph API
│   ├── JwtService.cs        # Generates JWT tokens
│   └── UserService.cs       # User business logic
├── Repositories/
│   └── UserRepository.cs    # Database operations
├── Models/
│   ├── User.cs
│   ├── FacebookUserInfo.cs
│   └── AuthResponse.cs
└── Data/
    └── AppDbContext.cs       # EF Core + SQLite
```

## How to Run

### Prerequisites
- .NET SDK 11 or newer

### Steps

```bash
cd backend/FacebookAuthApi
dotnet restore
dotnet run
```

The API will start at `http://localhost:5000` (or the port shown in the console).

## Required Environment Variables / Configuration

Edit `appsettings.json` or set environment variables:

| Key | Description | Example |
|-----|-------------|---------|
| `Jwt__Secret` | Secret key for signing JWTs (min 32 chars) | `my-super-secret-key-32-chars-min` |
| `Jwt__Issuer` | JWT issuer | `FacebookAuthApi` |
| `Jwt__Audience` | JWT audience | `FacebookAuthApiClients` |
| `Jwt__ExpiryHours` | Token expiry in hours | `24` |
| `ConnectionStrings__DefaultConnection` | SQLite connection string | `Data Source=app.db` |

> The app uses SQLite by default. The database file `app.db` is auto-created on first run.

## Authentication Flow

1. Client sends Facebook access token to `POST /api/auth/facebook`
2. Backend calls Facebook Graph API: `https://graph.facebook.com/me?fields=id,name,email,picture&access_token=TOKEN`
3. If valid, backend finds or creates the user in SQLite
4. Backend generates a signed JWT containing `userId`, `name`, `email`, `facebook_id`
5. JWT is returned to the client
6. Client attaches JWT as `Authorization: Bearer <token>` header on all future requests

## Endpoints

### POST /api/auth/facebook

Validates a Facebook access token and returns a JWT.

**Request:**
```json
{
  "accessToken": "EAABwzLixnjYBAOZD..."
}
```

**Response (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "facebookId": "123456789",
    "name": "John Doe",
    "email": "john@example.com",
    "pictureUrl": "https://..."
  }
}
```

**Response (401):**
```json
{ "message": "Invalid or expired Facebook token" }
```

### GET /api/me

Returns the authenticated user. Requires `Authorization: Bearer <jwt>` header.

**Response (200):**
```json
{
  "id": 1,
  "facebookId": "123456789",
  "name": "John Doe",
  "email": "john@example.com",
  "pictureUrl": "https://..."
}
```

## Testing with curl

```bash
# Step 1: Exchange Facebook token for JWT
curl -X POST http://localhost:5000/api/auth/facebook \
  -H "Content-Type: application/json" \
  -d '{"accessToken": "YOUR_FACEBOOK_ACCESS_TOKEN"}'

# Step 2: Use the returned JWT to call protected endpoint
curl http://localhost:5000/api/me \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

> To get a test Facebook access token, use the [Facebook Graph API Explorer](https://developers.facebook.com/tools/explorer/).
