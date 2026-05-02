# Facebook Auth - Angular Frontend

Angular 17 web app with Facebook Login that authenticates via the .NET backend.

## Project Structure

```
src/
├── index.html                    # Loads Facebook JS SDK
├── main.ts                       # Bootstrap entry
├── styles.css
├── environments/
│   ├── environment.ts            # Dev config (apiUrl, facebookAppId)
│   └── environment.prod.ts       # Prod config
└── app/
    ├── app.module.ts             # Registers components, interceptor
    ├── app-routing.module.ts     # Routes: /login, /home
    ├── app.component.ts          # Root component (router outlet)
    ├── models/
    │   └── user.model.ts         # User and AuthResponse interfaces
    ├── services/
    │   ├── auth.service.ts       # Facebook login, JWT storage
    │   └── api.service.ts        # HTTP calls to /api/me
    ├── interceptors/
    │   └── auth.interceptor.ts   # Attaches JWT to every request
    ├── guards/
    │   └── auth.guard.ts         # Protects /home route
    └── components/
        ├── login/                # Login page
        └── home/                 # Home page (shows user info)
```

## How to Run

### Prerequisites
- Node.js 18+ and npm installed

### Steps

```bash
cd angular-app
npm install
npm start
```

The app will be available at `http://localhost:4200`.

## Required Configuration

### 1. Set your Facebook App ID

Edit `src/index.html`:
```javascript
appId: 'YOUR_FACEBOOK_APP_ID',
```

Or set it in `src/environments/environment.ts`:
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000',
  facebookAppId: 'YOUR_FACEBOOK_APP_ID'
};
```

### 2. Set your backend URL

Edit `src/environments/environment.ts`:
```typescript
apiUrl: 'http://localhost:5000'
```

### 3. Facebook App Settings

In your [Facebook Developer Console](https://developers.facebook.com/):
- Go to **Facebook Login → Settings**
- Add `http://localhost:4200` to **Valid OAuth Redirect URIs**
- Make sure your app is in **Development** mode during testing

## Authentication Flow

1. User clicks "Login with Facebook"
2. `AuthService.loginWithFacebook()` calls `FB.login()` via the Facebook JS SDK
3. Facebook returns an `accessToken`
4. The token is sent to `POST /api/auth/facebook` on the backend
5. Backend validates the token and returns a JWT + user data
6. JWT is stored in `localStorage`
7. `AuthInterceptor` automatically attaches `Authorization: Bearer <jwt>` to all subsequent requests
8. `/home` route is protected by `AuthGuard` — redirects to `/login` if no JWT

## Key Files

| File | Purpose |
|------|---------|
| `auth.service.ts` | Wraps Facebook SDK login, stores/clears JWT |
| `auth.interceptor.ts` | Adds JWT header to every outgoing HTTP request |
| `auth.guard.ts` | Blocks unauthenticated access to protected routes |
| `api.service.ts` | Calls `GET /api/me` to fetch user from backend |
| `environment.ts` | API URL and Facebook App ID config |

## Testing

1. Start the .NET backend (`dotnet run` in `backend/FacebookAuthApi/`)
2. Start the Angular app (`npm start` in `angular-app/`)
3. Open `http://localhost:4200`
4. You will be redirected to `/login`
5. Click "Login with Facebook" → complete the Facebook login
6. You will be redirected to `/home` with your user data displayed
7. Refresh the page — the JWT in localStorage keeps you logged in
8. Click Logout to clear the session
