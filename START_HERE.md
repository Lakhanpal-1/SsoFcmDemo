# Start Here

Use these steps every time you turn on your PC.

## 1. Open Docker Desktop

Start **Docker Desktop** from the Windows Start menu and wait until it says Docker is running.

## 2. Start Keycloak

Open PowerShell:

```powershell
cd D:\HRSystemMicroServices\AuthService\SsoFcmDemo
.\scripts\start-keycloak.ps1
```

Keycloak admin:

```text
http://localhost:8081
```

Admin login:

```text
admin / admin
```

## 3. Start Backend API

Open a second PowerShell:

```powershell
cd D:\HRSystemMicroServices\AuthService\SsoFcmDemo
.\scripts\start-api.ps1
```

Swagger:

```text
http://localhost:5215/swagger
```

## 4. Start Frontend

Open a third PowerShell:

```powershell
cd D:\HRSystemMicroServices\AuthService\SsoFcmDemo
.\scripts\start-frontend.ps1
```

Frontend:

```text
http://localhost:3000
```

## Demo Flow

1. Open `http://localhost:3000`.
2. Click **Sign in**.
3. Login with your Keycloak test user, for example `testuser / Test@123`.
4. Click **Load profile**.
5. Click **Register**.
6. Click **Send**.

The notification endpoint returns demo message IDs until you configure a real Firebase service-account JSON.
