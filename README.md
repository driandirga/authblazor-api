# AuthBlazorAPI

ASP.NET Core Web API backend for the **AuthBlazor** authentication application. Provides REST endpoints for user registration and login with in-memory data storage.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET 8) — Minimal API |
| Language | C# |
| Data Store | In-memory (singleton `AuthService`) |
| Password | SHA-256 hashing |
| CORS | Enabled for all origins (development) |

---

## Input Validation Rules

The API enforces the following validation constraints:
- **Username**: Must be at least **8 characters** long (cannot be null or empty).
- **Password**: Must be at least **6 characters** long (cannot be null or empty).

---

## Project Structure

```
AuthBlazorAPI/
+-- DTOs/
¦   +-- AuthResponse.cs       # Shared response DTO (Success, Message)
¦   +-- LoginRequest.cs       # Login request DTO (Username, Password)
¦   +-- RegisterRequest.cs    # Register request DTO (Username, Password)
+-- Endpoints/
¦   +-- AuthEndpoints.cs      # Minimal API route mapping (/api/auth/*)
+-- Models/
¦   +-- User.cs               # Internal User model
+-- Services/
¦   +-- IAuthService.cs       # Auth service interface
¦   +-- AuthService.cs        # In-memory auth logic (register, login, hashing)
+-- Properties/
¦   +-- launchSettings.json
+-- appsettings.json          # Configured to run on http://localhost:5000
+-- appsettings.Development.json
+-- Program.cs                # App bootstrap, DI registration, CORS, route mapping
```

---

## API Endpoints

Base path: `/api/auth`

### `POST /api/auth/register`

Registers a new user.

**Request Body**
*(Note: Username must be at least 8 characters; password must be at least 6 characters)*
```json
{
  "username": "johndoe123",
  "password": "secret123"
}
```

**Responses**

| Status | Meaning |
|---|---|
| `200 OK` | Registration successful |
| `400 Bad Request` | Username already exists, validation failed, or invalid input |

**Response Body (Success)**
```json
{
  "success": true,
  "message": "Registration successful."
}
```

**Response Body (Validation Failure)**
```json
{
  "success": false,
  "message": "Username must be at least 8 characters long."
}
```

---

### `POST /api/auth/login`

Authenticates an existing user.

**Request Body**
```json
{
  "username": "johndoe123",
  "password": "secret123"
}
```

**Responses**

| Status | Meaning |
|---|---|
| `200 OK` | Login successful |
| `401 Unauthorized` | Invalid username or password, or validation failed |

**Response Body**
```json
{
  "success": true,
  "message": "Login successful."
}
```

---

## Configuration

`appsettings.json` — the API listens on port **5000** by default:

```json
{
  "Urls": "http://localhost:5000"
}
```

To change the port, update the `Urls` value and update the Blazor frontend's `ApiBaseUrl` accordingly.

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run

```bash
cd AuthBlazorAPI
dotnet run
```

The API will be available at: `http://localhost:5000`

---

## CORS

During development, CORS is configured to allow **any origin, header, and method** via the `BlazorClient` policy. Restrict this appropriately before deploying to production.

---

## Notes

- User data is stored **in-memory only** — all records are lost when the server restarts.
- Passwords are hashed with **SHA-256** before being stored; plaintext passwords are never persisted.
- No authentication tokens (JWT, cookies) are issued — session state is managed entirely on the frontend.
