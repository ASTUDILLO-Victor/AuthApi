# AuthApi — Sistema de Autenticación Completo

## 1. Crear el proyecto

```bash
dotnet new webapi -n AuthApi
cd AuthApi
```

## 2. Instalar paquetes

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Swashbuckle.AspNetCore --version 10.2.1
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package BCrypt.Net-Next
dotnet remove package Microsoft.AspNetCore.OpenApi
```

## 3. Comandos frecuentes

| Comando | Para qué sirve |
|---|---|
| `dotnet run` | Ejecutar la API |
| `dotnet ef migrations add Nombre` | Crear una migration |
| `dotnet ef database update` | Aplicar migrations |
| `dotnet ef migrations remove` | Deshacer última migration |
| `Ctrl+C` | Detener la API |

## 4. Estructura de carpetas

```
AuthApi/
├── src/
│   ├── Controllers/
│   ├── Services/
│   │   └── Interfaces/
│   ├── Repositories/
│   │   └── Interfaces/
│   ├── Models/
│   │   ├── Entities/
│   │   └── DTOs/
│   └── Data/
├── appsettings.json
├── Program.cs
└── AuthApi.csproj
```

## 5. appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=authdb;Username=postgres;Password=TU_PASSWORD"
  },
  "Jwt": {
    "Key": "esta-es-mi-clave-secreta-muy-larga-para-jwt-2026",
    "Issuer": "AuthApi",
    "Audience": "AuthApiUsers",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## 6. Program.cs

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AuthApi.Data;
using AuthApi.Repositories;
using AuthApi.Repositories.Interfaces;
using AuthApi.Services;
using AuthApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Repositorios
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ITokenBlacklistRepository, TokenBlacklistRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

## 7. Entidades

### Usuario.cs
```csharp
namespace AuthApi.Models.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Rol { get; set; } = "Cliente";
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
    public DateTime? UltimoLogin { get; set; }
    public List<RefreshToken> RefreshTokens { get; set; } = new();
}
```

### RefreshToken.cs
```csharp
namespace AuthApi.Models.Entities;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = "";
    public DateTime FechaExpiracion { get; set; }
    public bool EstaRevocado { get; set; } = false;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
```

### TokenBlacklist.cs
```csharp
namespace AuthApi.Models.Entities;

public class TokenBlacklist
{
    public int Id { get; set; }
    public string Token { get; set; } = "";
    public DateTime FechaExpiracion { get; set; }
    public DateTime FechaAgregado { get; set; } = DateTime.Now;
}
```

## 8. DTOs

### AuthDTO.cs
```csharp
namespace AuthApi.Models.DTOs;

public class RegistroDTO
{
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Password { get; set; } = "";
    public string ConfirmarPassword { get; set; } = "";
}

public class LoginDTO
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AuthResponseDTO
{
    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime? UltimoLogin { get; set; }
}

public class RefreshTokenDTO
{
    public string RefreshToken { get; set; } = "";
}

public class PerfilResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
    public DateTime? UltimoLogin { get; set; }
}

public class ActualizarPerfilDTO
{
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Telefono { get; set; } = "";
}

public class CambiarPasswordDTO
{
    public string PasswordActual { get; set; } = "";
    public string NuevoPassword { get; set; } = "";
    public string ConfirmarPassword { get; set; } = "";
}
```

## 9. AppDbContext

```csharp
using Microsoft.EntityFrameworkCore;
using AuthApi.Models.Entities;

namespace AuthApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<TokenBlacklist> TokenBlacklist { get; set; }
}
```

## 10. Endpoints

| Verbo | Endpoint | Acceso | Descripción |
|---|---|---|---|
| POST | `/api/auth/registro` | Público | Registrar usuario |
| POST | `/api/auth/login` | Público | Iniciar sesión |
| POST | `/api/auth/logout` | Autenticado | Cerrar sesión |
| POST | `/api/auth/refresh` | Público | Renovar access token |
| GET | `/api/auth/perfil` | Autenticado | Ver mi perfil |
| PUT | `/api/auth/perfil` | Autenticado | Actualizar perfil |
| PUT | `/api/auth/cambiar-password` | Autenticado | Cambiar contraseña |
| GET | `/api/usuarios` | Admin | Listar todos los usuarios |
| PUT | `/api/usuarios/{id}/desactivar` | Admin | Desactivar usuario |

## 11. Reglas de negocio

- `ConfirmarPassword` debe coincidir con `Password`
- Email único — no puede registrarse dos veces
- Al hacer login se actualiza `UltimoLogin`
- Usuario desactivado no puede hacer login
- Para cambiar password debe verificar password actual
- Logout agrega AccessToken a blacklist y revoca RefreshToken
- Refresh verifica que el RefreshToken no esté revocado ni expirado

## 12. JSONs para probar

### Registro
```json
{
    "nombre": "Victor",
    "apellido": "Astudillo",
    "email": "victor@mail.com",
    "telefono": "0991234567",
    "password": "Mi123456!",
    "confirmarPassword": "Mi123456!"
}
```

### Login
```json
{
    "email": "victor@mail.com",
    "password": "Mi123456!"
}
```

### Refresh Token
```json
{
    "refreshToken": "TOKEN_AQUI"
}
```

### Actualizar perfil
```json
{
    "nombre": "Victor",
    "apellido": "Astudillo",
    "telefono": "0997654321"
}
```

### Cambiar password
```json
{
    "passwordActual": "Mi123456!",
    "nuevoPassword": "NuevaClave789!",
    "confirmarPassword": "NuevaClave789!"
}
```

## 13. Orden de pruebas

1. POST registro → recibe AccessToken + RefreshToken
2. POST login → recibe AccessToken + RefreshToken + UltimoLogin actualizado
3. GET perfil con token → ver mis datos
4. PUT perfil → actualizar nombre/apellido/telefono
5. PUT cambiar-password → cambiar contraseña
6. POST refresh → con RefreshToken obtener nuevo AccessToken
7. POST logout → tokens invalidados
8. POST refresh después de logout → debe fallar
9. POST login con usuario desactivado → debe fallar
10. GET usuarios sin token → 401
11. GET usuarios con token Cliente → 403
12. GET usuarios con token Admin → 200