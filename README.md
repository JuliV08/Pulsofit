# Pulsofit

Aplicación web de gestión construida con **ASP.NET Core MVC (.NET 8)** y **PostgreSQL**.
Incluye login con sesión, hash de contraseñas con BCrypt y ABM (Alta-Baja-Modificación) de **Usuarios**, **Roles** y **Vehículos**.

Trabajo práctico — cubre conexión a base de datos, login, sesiones, seguridad de contraseñas y patrón MVC con capa de acceso a datos (DAL).

---

## 🧱 Stack técnico

| Componente | Detalle |
|------------|---------|
| Framework  | ASP.NET Core MVC, .NET 8 |
| Base de datos | PostgreSQL 18 |
| Driver | Npgsql 10 (ADO.NET, sin Entity Framework) |
| Passwords | BCrypt.Net-Next (hash irreversible) |
| Auth | Sesión HTTP (`HttpContext.Session`) |
| UI | Bootstrap 5 + CSS dark theme propio |

---

## ✅ Credenciales de acceso

| Usuario | Contraseña |
|---------|-----------|
| `admin` | `admin123` |

---

# 🚀 Cómo correrlo en una notebook NUEVA (paso a paso)

Esta guía asume una notebook con **Windows** que **NO tiene PostgreSQL ni .NET instalados**.
Seguí los pasos en orden.

## Paso 1 — Instalar el .NET 8 SDK

1. Descargá el **.NET 8 SDK** desde: https://dotnet.microsoft.com/download/dotnet/8.0
   (elegí "SDK x64" para Windows)
2. Instalalo con los valores por defecto.
3. **Cerrá y volvé a abrir** cualquier terminal para que tome el PATH.
4. Verificá en una terminal nueva:
   ```powershell
   dotnet --version
   ```
   Debe mostrar algo como `8.0.xxx`.

> Alternativa por terminal (si tenés winget):
> ```powershell
> winget install Microsoft.DotNet.SDK.8
> ```

## Paso 2 — Instalar PostgreSQL

1. Descargá el instalador de **PostgreSQL** (versión 16, 17 o 18) desde:
   https://www.postgresql.org/download/windows/
   (botón "Download the installer" → EDB)
2. Ejecutá el instalador. Durante la instalación:
   - **Password del superusuario `postgres`:** poné exactamente **`admin123`**
     👉 Si ponés esta contraseña, no hay que tocar ninguna configuración después.
   - **Port:** dejá **`5432`** (el default).
   - El resto, todo por defecto. (Se instala también **pgAdmin**, opcional.)
3. Terminada la instalación, ya tenés el servidor PostgreSQL corriendo como servicio.

> 💡 Si por algún motivo pusiste otra contraseña, mirá el **Paso 5** para ajustarla.

## Paso 3 — Clonar el repositorio

Abrí una terminal (PowerShell) en la carpeta donde quieras el proyecto y ejecutá:

```powershell
git clone https://github.com/JuliV08/Pulsofit.git
cd Pulsofit
```

## Paso 4 — Crear la base de datos y cargar las tablas

El proyecto trae el script `Pulsofit/sql/setup_pg.sql` con las tablas y los datos iniciales
(usuario admin, roles y vehículos de ejemplo).

### Opción A — Con la terminal (rápida)

Desde la carpeta del repo (`Pulsofit/`), ejecutá estos dos comandos.
Ajustá la ruta de `psql.exe` a tu versión de PostgreSQL si no es la 18:

```powershell
# 1. Crear la base de datos (te va a pedir la password: admin123)
& "C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -c "CREATE DATABASE pulsofitdb;"

# 2. Cargar tablas y datos
& "C:\Program Files\PostgreSQL\18\bin\psql.exe" -U postgres -d pulsofitdb -f "Pulsofit\sql\setup_pg.sql"
```

Al final del segundo comando deberías ver:

```
   tabla   | count
-----------+-------
 roles     |     2
 usuarios  |     1
 vehiculos |     3
```

> ⚠️ **Importante:** la base se llama `pulsofitdb` en **minúsculas**.
> PostgreSQL distingue mayúsculas/minúsculas en los nombres de base, y el proyecto
> está configurado para `pulsofitdb`. No la crees como `PulsofitDB`.

### Opción B — Con pgAdmin (interfaz gráfica)

1. Abrí **pgAdmin** → conectate al servidor (password `admin123`).
2. Click derecho en **Databases** → **Create** → **Database** → Name: `pulsofitdb` → **Save**.
3. Click derecho en la base `pulsofitdb` → **Query Tool**.
4. Abrí el archivo `Pulsofit/sql/setup_pg.sql` (ícono de carpeta) y ejecutalo con **F5**.

## Paso 5 — (Solo si usaste otra contraseña) Ajustar el connection string

Si en el Paso 2 pusiste una contraseña distinta de `admin123`, editá el archivo:

```
Pulsofit/appsettings.json
```

y cambiá la línea de conexión por tu contraseña:

```json
"PulsofitDB": "Host=localhost;Port=5432;Database=pulsofitdb;Username=postgres;Password=TU_CONTRASEÑA"
```

Si usaste `admin123`, **no toques nada**.

## Paso 6 — Correr la aplicación

Desde la carpeta del proyecto (la que contiene el `.csproj`):

```powershell
cd Pulsofit
dotnet run
```

La primera vez tarda un poco (descarga paquetes NuGet y compila). Cuando veas:

```
Now listening on: http://localhost:5002
```

abrí el navegador en 👉 **http://localhost:5002**

Iniciá sesión con **`admin` / `admin123`**.

Para detener la app: `Ctrl + C` en la terminal.

---

## 🗂️ Estructura del proyecto

```
Pulsofit/
├── Controllers/        # Lógica MVC (Usuario, Home, Rol, Vehiculo)
├── DAL/                # Capa de acceso a datos (Npgsql)
├── Models/             # Entidades y ViewModels
├── Views/              # Vistas Razor (.cshtml)
├── wwwroot/css/        # Estilos (dark theme)
├── sql/setup_pg.sql    # Script de creación de BD + datos
├── appsettings.json    # Connection string
└── Program.cs          # Configuración (sesiones, DI, routing)
```

---

## 🩺 Problemas comunes

| Síntoma | Causa / Solución |
|---------|------------------|
| `Error al conectar con la base de datos` al loguear | El connection string no coincide con tu PostgreSQL. Revisá password y que la base se llame `pulsofitdb` (minúsculas). Ver Paso 5. |
| `la base de datos "PulsofitDB" no existe` | Creaste la base con mayúsculas. Borrala y creala como `pulsofitdb`. |
| `autentificación password falló para el usuario postgres` en **pgAdmin** | pgAdmin guardó una contraseña vieja. Es un problema **solo de pgAdmin**, no de la app. Cuando te pida la clave, ingresá la correcta (`admin123`). |
| `dotnet no se reconoce...` | No reiniciaste la terminal tras instalar el SDK, o no está en el PATH. Abrí una terminal nueva. |
| El puerto 5002 está ocupado | Cerrá instancias previas de la app, o cambiá el puerto en `Pulsofit/Properties/launchSettings.json`. |

---

## 🔐 Nota de seguridad

Las contraseñas de los usuarios se guardan **hasheadas con BCrypt** (nunca en texto plano).
La contraseña de la base de datos en `appsettings.json` es solo para uso local/académico.
