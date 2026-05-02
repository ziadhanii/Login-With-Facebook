# Facebook Authentication System

A complete full-stack authentication system using **Facebook Login only**, consisting of three projects.

---

## Projects Overview

| Project | Tech | Directory |
|---------|------|-----------|
| Backend API | ASP.NET Core 8 + SQLite | `backend/` |
| Mobile App | Flutter | `flutter-app/` |
| Web App | Angular 17 | `angular-app/` |

---

## Auth Flow (all three clients)

```
Client                     Backend                    Facebook
  │                           │                           │
  │── Login with Facebook ──> │                           │
  │                           │                           │
  │   (Facebook SDK/Login)    │                           │
  │<─── Facebook access token─│                           │
  │                           │                           │
  │── POST /api/auth/facebook ─>                          │
  │        {accessToken}      │── GET graph.facebook.com ─>
  │                           │<── user info (id,name,email)
  │                           │                           │
  │                           │  find/create user in DB   │
  │                           │  generate JWT             │
  │<── {token, user} ─────────│                           │
  │                           │                           │
  │  store JWT                │                           │
  │                           │                           │
  │── GET /api/me ─────────── >                           │
  │   Authorization: Bearer JWT                           │
  │<── {user data} ───────────│                           │
```

---

## Quick Start

### Step 1 — Create a Facebook App

1. Go to [developers.facebook.com](https://developers.facebook.com/)
2. Create a new app → **Consumer** type
3. Add **Facebook Login** product
4. Note your **App ID** and **Client Token**
5. Add your redirect URIs (localhost URLs during development)

### Step 2 — Start the Backend

```bash
cd backend/FacebookAuthApi

# Edit appsettings.json: set Jwt:Secret to a secure random string (min 32 chars)

dotnet restore
dotnet run
# API running at http://localhost:5000
```

### Step 3a — Run the Angular Web App

```bash
cd angular-app

# Edit src/environments/environment.ts:
#   facebookAppId: 'YOUR_APP_ID'
#   apiUrl: 'http://localhost:5000'

# Edit src/index.html:
#   appId: 'YOUR_FACEBOOK_APP_ID'

npm install
npm start
# App running at http://localhost:4200
```

### Step 3b — Run the Flutter Mobile App

```bash
cd flutter-app

# Edit lib/services/api_service.dart:
#   static const String baseUrl = 'http://YOUR_LOCAL_IP:5000';

# Configure Facebook SDK in android/ios platform files (see flutter-app/README.md)

flutter pub get
flutter run
```

---

## API Reference

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/facebook` | None | Exchange Facebook token for JWT |
| GET | `/api/me` | Bearer JWT | Get current user |

### POST /api/auth/facebook

**Request body:**
```json
{ "accessToken": "EAABwzLix..." }
```

**Response:**
```json
{
  "token": "eyJhbGci...",
  "user": {
    "id": 1,
    "facebookId": "123456",
    "name": "John Doe",
    "email": "john@example.com",
    "pictureUrl": "https://..."
  }
}
```

---

## Configuration Summary

### Backend (`backend/FacebookAuthApi/appsettings.json`)
```json
{
  "Jwt": {
    "Secret": "YOUR_32+_CHAR_SECRET",
    "Issuer": "FacebookAuthApi",
    "Audience": "FacebookAuthApiClients",
    "ExpiryHours": "24"
  }
}
```

### Angular (`angular-app/src/environments/environment.ts`)
```typescript
export const environment = {
  apiUrl: 'http://localhost:5000',
  facebookAppId: 'YOUR_FACEBOOK_APP_ID'
};
```

### Flutter (`flutter-app/lib/services/api_service.dart`)
```dart
static const String baseUrl = 'http://YOUR_MACHINE_IP:5000';
```

---

## Detailed Documentation

- [Backend README](backend/README.md)
- [Flutter App README](flutter-app/README.md)
- [Angular App README](angular-app/README.md)
