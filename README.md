# Login With Facebook

One account system, three pieces: an ASP.NET Core API that turns a Facebook login into a session of its own, plus an Angular web app and a Flutter mobile app that both use it. Facebook is the only way in, so there is no password to store, reset or leak.

## How a login works

```
Angular / Flutter                API                         Facebook
     |                            |                             |
     |-- Facebook login --------->|                             |
     |<- Facebook access token ---|                             |
     |                            |                             |
     |-- POST /api/auth/facebook ->|-- GET graph.facebook.com -->|
     |   { accessToken }          |<- id, name, email, picture-|
     |                            |  find or create the user    |
     |                            |  sign a JWT                 |
     |<- { token, user } ---------|                             |
     |                            |                             |
     |-- GET /api/me ------------->|                             |
     |   Authorization: Bearer JWT|                             |
     |<- { user } ----------------|                             |
```

The Facebook token is only used to prove who the person is. Everything after that travels as the API's own JWT, so the app never has to keep a Facebook token around.

## Layout

| Directory | What it is | Built with |
| --- | --- | --- |
| `backend/` | The API: exchanges the Facebook token, stores users, issues JWTs | ASP.NET Core Web API, EF Core, SQLite, JWT bearer |
| `angular-app/` | Web client: Facebook login button, stores the JWT, calls `/api/me` | Angular, TypeScript |
| `flutter-app/` | Mobile client: same flow with the Facebook SDK | Flutter, Dart |

## Run it

### 1. Create the Facebook app

At [developers.facebook.com](https://developers.facebook.com/) create an app of type Consumer, add the Facebook Login product, and copy the App ID. Add your localhost URLs as valid redirect URIs while developing.

### 2. Start the API

The whole backend comes up with one command:

```bash
cp .env.example .env      # then edit JWT_SECRET
docker compose up
```

The API listens on <http://localhost:8080>, and its SQLite database lives on a Docker volume, so accounts survive a restart. There is nothing else to install: no database server, no migration step.

Without Docker:

```bash
cd backend/FacebookAuthApi
dotnet restore
dotnet run
```

Set `Jwt:Secret` in `appsettings.json` to a random string of at least 32 characters before running this anywhere but your own machine. The database is a SQLite file created on first start, so there is nothing to install or migrate.

### 3. Run a client

Web:

```bash
cd angular-app
npm install
npm start          # http://localhost:4200
```

Put your Facebook App ID in `src/environments/environment.ts` and `src/index.html`, and point `apiUrl` at the API.

Mobile:

```bash
cd flutter-app
flutter pub get
flutter run
```

Put your machine's LAN address in `lib/services/api_service.dart` (a phone cannot reach `localhost`), and configure the Facebook SDK for Android and iOS as described in `flutter-app/README.md`.

## API

| Method | Route | Auth | What it does |
| --- | --- | --- | --- |
| POST | `/api/auth/facebook` | none | Takes `{ "accessToken": "..." }`, checks it against the Facebook Graph API, creates the user if this is their first login, returns `{ token, user }` |
| GET | `/api/me` | `Authorization: Bearer <token>` | Returns the user behind the token: id, facebook id, name, email, picture |

A bad or expired Facebook token answers `401` with `{ "message": "Invalid or expired Facebook token" }`.

## Configuration

`backend/FacebookAuthApi/appsettings.json`:

| Key | Meaning |
| --- | --- |
| `Jwt:Secret` | The key the API signs its own tokens with, at least 32 characters. Replace the placeholder. |
| `Jwt:Issuer`, `Jwt:Audience` | Must match between the token the API signs and the validation it does. |
| `Jwt:ExpiryHours` | How long an issued token stays valid, 24 by default. |
| `ConnectionStrings:DefaultConnection` | SQLite file, `Data Source=app.db` by default. |

Every value can also come from environment variables (`Jwt__Secret` and so on), which is the right way to set the secret anywhere public.

## More detail

- [Backend README](backend/README.md) - endpoints, config table, curl walkthrough
- [Flutter README](flutter-app/README.md) - Facebook SDK setup per platform
- [Angular README](angular-app/README.md) - project structure and scripts
