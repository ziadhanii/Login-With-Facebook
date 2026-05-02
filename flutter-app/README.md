# Facebook Auth - Flutter App

Flutter mobile app with Facebook Login that authenticates via the .NET backend.

## Project Structure

```
lib/
├── main.dart                  # Entry point + splash/auth check
├── models/
│   └── user_model.dart        # User data model
├── screens/
│   ├── login_screen.dart      # Login with Facebook button
│   └── home_screen.dart       # Display authenticated user info
└── services/
    ├── auth_service.dart      # Facebook login + token storage
    └── api_service.dart       # HTTP calls to .NET backend
```

## How to Run

### Prerequisites
- Flutter SDK installed (3.x+)
- Android Studio or Xcode (for device/emulator)
- A Facebook Developer App configured

### Steps

```bash
cd flutter-app
flutter pub get
flutter run
```

## Required Configuration

### 1. Set your backend URL

Edit `lib/services/api_service.dart`:
```dart
static const String baseUrl = 'http://YOUR_BACKEND_IP:5000';
```

> Use your machine's local network IP (not `localhost`) when running on a physical device or Android emulator.

### 2. Facebook App Setup

#### Android (`android/app/src/main/res/values/strings.xml`):
```xml
<?xml version="1.0" encoding="utf-8"?>
<resources>
    <string name="app_name">FacebookAuthApp</string>
    <string name="facebook_app_id">YOUR_FACEBOOK_APP_ID</string>
    <string name="fb_login_protocol_scheme">fbYOUR_FACEBOOK_APP_ID</string>
    <string name="facebook_client_token">YOUR_CLIENT_TOKEN</string>
</resources>
```

#### Android (`android/app/src/main/AndroidManifest.xml`) — add inside `<application>`:
```xml
<meta-data android:name="com.facebook.sdk.ApplicationId" android:value="@string/facebook_app_id"/>
<meta-data android:name="com.facebook.sdk.ClientToken" android:value="@string/facebook_client_token"/>
<activity android:name="com.facebook.FacebookActivity" android:configChanges="keyboard|keyboardHidden|screenLayout|screenSize|orientation" android:label="@string/app_name" />
<activity android:name="com.facebook.CustomTabActivity" android:exported="true">
  <intent-filter>
    <action android:name="android.intent.action.VIEW" />
    <category android:name="android.intent.category.DEFAULT" />
    <category android:name="android.intent.category.BROWSABLE" />
    <data android:scheme="@string/fb_login_protocol_scheme" />
  </intent-filter>
</activity>
```

#### iOS (`ios/Runner/Info.plist`) — add inside `<dict>`:
```xml
<key>CFBundleURLTypes</key>
<array>
  <dict>
    <key>CFBundleURLSchemes</key>
    <array>
      <string>fbYOUR_FACEBOOK_APP_ID</string>
    </array>
  </dict>
</array>
<key>FacebookAppID</key>
<string>YOUR_FACEBOOK_APP_ID</string>
<key>FacebookClientToken</key>
<string>YOUR_CLIENT_TOKEN</string>
<key>FacebookDisplayName</key>
<string>FacebookAuthApp</string>
<key>LSApplicationQueriesSchemes</key>
<array>
  <string>fbapi</string>
  <string>fb-messenger-share-api</string>
</array>
```

## Authentication Flow

1. User taps "Login with Facebook"
2. Facebook SDK opens login dialog → returns access token
3. App calls `POST /api/auth/facebook` with the token
4. Backend validates the token and returns a JWT + user info
5. JWT is stored securely using `flutter_secure_storage`
6. On app restart, stored JWT is used to call `GET /api/me`

## Dependencies

| Package | Purpose |
|---------|---------|
| `flutter_facebook_auth` | Facebook Login SDK |
| `http` | HTTP requests to backend |
| `flutter_secure_storage` | Secure JWT storage (Keychain/Keystore) |
