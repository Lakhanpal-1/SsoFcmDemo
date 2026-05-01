# SSO + Firebase FCM Demo

Demo ASP.NET Core solution for Keycloak SSO and Firebase Cloud Messaging.

## What This Project Shows

- Keycloak SSO login from a browser frontend.
- ASP.NET Core API validating Keycloak JWT access tokens.
- Protected profile API using authenticated user claims.
- Device-token registration API.
- Firebase/FCM notification API with demo message IDs until real Firebase credentials are configured.
- GitHub-ready backend/frontend folder structure.

## Quick Start

Start here after opening your PC:

[START_HERE.md](./START_HERE.md)

## Structure

```text
SsoFcmDemo/
  .github/
    workflows/
  src/
    backend/
      SsoFcmDemo.API
      SsoFcmDemo.Application
      SsoFcmDemo.Contracts
      SsoFcmDemo.Domain
      SsoFcmDemo.Infrastructure
    frontend/
      README.md
  docs/
    keycloak-setup.md
```

## Run Keycloak

```powershell
.\scripts\start-keycloak.ps1
```

Open `http://localhost:8081` and login with:

```text
username: admin
password: admin
```

Create:

- Realm: `sso-fcm-demo`
- Client: `sso-fcm-demo-api`
- User: any demo user

The API expects:

```json
"Keycloak": {
  "Authority": "http://localhost:8081/realms/sso-fcm-demo",
  "Audience": "sso-fcm-demo-api",
  "RequireHttpsMetadata": false
}
```

## Run API

```powershell
.\scripts\start-api.ps1
```

Open:

```text
http://localhost:5215/openapi/v1.json
```

Swagger UI:

```text
http://localhost:5215/swagger
```

## Run Frontend

```powershell
.\scripts\start-frontend.ps1
```

Open:

```text
http://localhost:3000
```

The frontend uses Keycloak login directly. Configure the Keycloak client with:

```text
Valid redirect URIs: http://localhost:3000/*
Web origins: http://localhost:3000
```

## Endpoints

- `GET /api/profile/me`
- `POST /api/devices/register-token`
- `POST /api/notifications/send`

All endpoints require:

```http
Authorization: Bearer <keycloak-access-token>
```

The frontend adds this header automatically after the user signs in.

## Firebase FCM

Put your Firebase service-account JSON somewhere outside git, then set:

```json
"Firebase": {
  "ServiceAccountPath": "D:\\path\\to\\firebase-service-account.json"
}
```

If no service account path is configured, the API returns demo message ids so you can test the flow before connecting real Firebase.

## Future Frontend

The demo frontend already lives under:

```text
src/frontend
```

You can replace it later with React, Angular, Blazor, or any frontend framework while keeping the same repo layout.

## Verify

```powershell
.\scripts\verify.ps1
```
