# Keycloak Setup

## 1. Start Keycloak

```powershell
docker compose up -d
```

Admin console:

```text
http://localhost:8081
```

Credentials:

```text
admin / admin
```

## 2. Create Realm

Create a realm named:

```text
sso-fcm-demo
```

## 3. Create API Client

Create a client named:

```text
sso-fcm-demo-api
```

For the frontend + API demo:

- Client authentication: off
- Standard flow: on
- Direct access grants: on

Use these login settings:

```text
Valid redirect URIs:
http://localhost:3000/*
http://localhost:5215/*

Web origins:
http://localhost:3000
```

If you also want to test Swagger authorization manually, add:

```text
http://localhost:5215/swagger/oauth2-redirect.html
```

## 4. Add Roles Claim

ASP.NET Core is configured to read roles from a claim named `roles`.

In Keycloak, add a client scope or mapper that puts user roles into a token claim named:

```text
roles
```

## 5. Get Demo Token

For quick testing, enable direct access grants and request a token:

```powershell
$body = @{
  client_id = "sso-fcm-demo-api"
  username = "<your-user>"
  password = "<your-password>"
  grant_type = "password"
}

Invoke-RestMethod `
  -Method Post `
  -Uri "http://localhost:8081/realms/sso-fcm-demo/protocol/openid-connect/token" `
  -Body $body
```

Use the returned `access_token` as:

```http
Authorization: Bearer <access_token>
```
