# 📖 Guía de Instalación — FerreteriaMVC

> Guía paso a paso para instalar, configurar y ejecutar la aplicación **FerreteriaMVC** en Windows con SQL Server y Windows Authentication.

---

## 📋 Requisitos Previos

Antes de comenzar, asegúrate de tener instalado lo siguiente:

| Software | Versión | ¿Lo tienes? |
|----------|---------|-------------|
| **SQL Server** (instancia MSSQLSERVER) | 2019 o superior | ✅ |
| **SQL Server Management Studio (SSMS)** | 18 o superior | ✅ |
| **.NET 8 SDK** | 8.0.x | ⚠️ Ver Paso 1 |
| **Git** (opcional) | Cualquier versión | Opcional |

---

## Paso 1: Instalar .NET 8 SDK

### 1.1 Verificar si ya está instalado

Abre **PowerShell** o **CMD** y ejecuta:

```powershell
dotnet --version
```

- Si muestra una versión que empieza con `8.0.xxx`, ya lo tienes ✅
- Si da error o muestra otra versión, continúa con el paso 1.2

### 1.2 Descargar e instalar

1. Ve a la página oficial de descargas:
   
   👉 **https://dotnet.microsoft.com/download/dotnet/8.0**

2. En la sección **SDK 8.0.xxx**, descarga el instalador para **Windows x64**:
   - Haz clic en el botón que dice **"Windows x64"** en la columna **Installers**
   
3. Ejecuta el instalador `.exe` descargado:
   - Haz clic en **"Instalar"**
   - Espera a que termine
   - Haz clic en **"Cerrar"**

4. **Cierra y vuelve a abrir** PowerShell/CMD (importante para que reconozca el nuevo PATH)

5. Verifica la instalación:

```powershell
dotnet --version
```

Debería mostrar algo como: `8.0.xxx`

> ⚠️ **IMPORTANTE**: Si después de instalar sigue sin reconocer el comando `dotnet`, reinicia tu computadora.

---

## Paso 2: Verificar SQL Server

### 2.1 Verificar que SQL Server está corriendo

1. Abre **SSMS** (SQL Server Management Studio)

2. Conéctate con estos datos:
   - **Tipo de servidor**: Motor de base de datos
   - **Nombre del servidor**: `.` (un punto, que significa instancia local por defecto)
   - **Autenticación**: **Autenticación de Windows**
   
3. Haz clic en **"Conectar"**

Si se conecta exitosamente, tu SQL Server está funcionando correctamente ✅

### 2.2 Si SQL Server no está corriendo

1. Abre **Servicios de Windows** (presiona `Win + R`, escribe `services.msc`, Enter)
2. Busca el servicio **"SQL Server (MSSQLSERVER)"**
3. Si está detenido, haz clic derecho → **Iniciar**
4. Asegúrate de que el **Tipo de inicio** sea **"Automático"**

---

## Paso 3: Obtener el proyecto

### Opción A: Si tienes Git

```powershell
git clone <url-del-repositorio>
cd FerreteriaMVC
```

### Opción B: Si ya tienes la carpeta del proyecto

Navega a la carpeta del proyecto en PowerShell:

```powershell
cd "C:\Users\User\Downloads\UNSCH\trabajo\FerreteriaMVC"
```

---

## Paso 4: Restaurar paquetes NuGet

Desde la raíz del proyecto (donde está `FerreteriaMVC.sln`), ejecuta:

```powershell
dotnet restore
```

Esto descargará todos los paquetes NuGet necesarios. Verás mensajes como:

```
  Determinando los proyectos a restaurar...
  Se restauró FerreteriaMVC.Web
  Se restauró FerreteriaMVC.Tests
```

> ⚠️ **Nota**: Necesitas conexión a internet para este paso.

---

## Paso 5: Compilar el proyecto

```powershell
dotnet build
```

Deberías ver:

```
  FerreteriaMVC.Web -> ...\bin\Debug\net8.0\FerreteriaMVC.Web.dll

Compilación satisfactoria.
    0 Advertencia(s)
    0 Error(es)
```

Si hay errores, revisa la sección de **Solución de Problemas** al final.

---

## Paso 6: Ejecutar la aplicación

```powershell
cd src\FerreteriaMVC.Web
dotnet run
```

### ¿Qué sucede al ejecutar?

1. La aplicación se conecta a SQL Server usando **Windows Authentication**
2. **Crea automáticamente** la base de datos `FerreteriaMVC` con todas las tablas
3. **Crea automáticamente** los 4 roles: Admin, Vendedor, Almacenero, Cliente
4. **Crea automáticamente** el usuario administrador
5. Inicia el servidor web

Verás en la consola algo como:

```
[INF] FerreteriaMVC iniciado correctamente
[INF] Now listening on: https://localhost:5001
[INF] Now listening on: http://localhost:5000
```

---

## Paso 7: Acceder a la aplicación

### 7.1 Abrir en el navegador

Abre tu navegador y ve a:

- 👉 **https://localhost:5001** (HTTPS)
- 👉 **http://localhost:5000** (HTTP)

> 💡 Si aparece una advertencia de certificado SSL, haz clic en **"Avanzado"** → **"Continuar al sitio"**. Esto es normal en desarrollo local.

### 7.2 Iniciar sesión como Administrador

Usa las siguientes credenciales para acceder al panel de administración:

| Campo | Valor |
|-------|-------|
| **Email** | `admin@ferreteria.com` |
| **Contraseña** | `Admin@123456` |

### 7.3 Navegación

- **Panel Admin**: `https://localhost:5001/Admin/Dashboard`
  - Dashboard con indicadores
  - Gestión de productos, categorías, proveedores
  - Registro de compras y ventas
  - Gestión de usuarios
  - Reportes

- **Tienda Pública**: `https://localhost:5001/`
  - Catálogo de productos
  - Carrito de compras
  - Sistema de pedidos

---

## Paso 8: Verificar en SSMS

Después de ejecutar la aplicación por primera vez, puedes verificar que todo se creó correctamente:

1. Abre **SSMS** y conéctate (Server: `.`, Windows Authentication)
2. Expande **Bases de datos**
3. Deberías ver la base de datos **FerreteriaMVC**
4. Expande **FerreteriaMVC** → **Tablas**
5. Verifica que existen tablas como:
   - `dbo.Productos`
   - `dbo.Categorias`
   - `dbo.Proveedores`
   - `dbo.Compras` / `dbo.DetallesCompra`
   - `dbo.Ventas` / `dbo.DetallesVenta`
   - `dbo.Pedidos` / `dbo.DetallesPedido`
   - `dbo.AspNetUsers` (usuarios Identity)
   - `dbo.AspNetRoles` (roles)

6. Para verificar que el admin se creó, ejecuta en una **Nueva consulta**:

```sql
SELECT u.Email, u.NombreCompleto, r.Name AS Rol
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id;
```

Deberías ver:

| Email | NombreCompleto | Rol |
|-------|----------------|-----|
| admin@ferreteria.com | Administrador del Sistema | Admin |

---

## Paso 9: Ejecutar las pruebas y ver cobertura de código

### 9.1 Pruebas rápidas (sin reporte de cobertura)

Desde la raíz del proyecto:

```powershell
cd "C:\Users\User\Downloads\UNSCH\trabajo\FerreteriaMVC"
dotnet test
```

### 9.2 Pruebas con reporte de cobertura (recomendado) ⭐

El proyecto incluye un script que ejecuta las pruebas, calcula la cobertura de código y genera un **reporte HTML** visual. 

Desde la raíz del proyecto, ejecuta:

```powershell
cd "C:\Users\User\Downloads\UNSCH\trabajo\FerreteriaMVC"
.\run-tests.ps1
```

> ⚠️ **Si PowerShell bloquea el script**, ejecuta primero:
> ```powershell
> Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
> ```
> Y luego vuelve a intentar `.\run-tests.ps1`

### ¿Qué hace el script?

1. **Limpia** resultados anteriores (`TestResults/` y `coverage/`)
2. **Ejecuta** todas las pruebas unitarias con recolección de cobertura
3. **Instala automáticamente** la herramienta `ReportGenerator` si no la tienes
4. **Genera** un reporte HTML con la cobertura detallada
5. **Abre** el reporte en tu navegador automáticamente

### ¿Qué verás en el reporte?

El reporte HTML se genera en la carpeta `coverage/index.html` y muestra:

- **Porcentaje de cobertura por clase** (líneas cubiertas vs totales)
- **Detalle línea por línea**: qué líneas de código fueron ejecutadas por los tests (verde) y cuáles no (rojo)
- **Resumen general** del proyecto

### Clases incluidas en la cobertura

El script mide cobertura **solo** de la lógica de negocio (Services):

| Clase | Descripción |
|-------|------------|
| `ProductoService` | Gestión de productos |
| `CategoriaService` | Gestión de categorías |
| `ProveedorService` | Gestión de proveedores |
| `CompraService` | Registro de compras |
| `VentaService` | Registro de ventas |
| `CarritoService` | Carrito de compras |
| `PedidoService` | Gestión de pedidos |
| `ReporteService` | Generación de reportes |

### Clases excluidas de la cobertura

Se excluyen porque no contienen lógica de negocio testeable:

- `Program.cs` (configuración de la app)
- `DbSeeder` (seed de datos iniciales)
- `Controllers` y `Areas` (se testean por separado)
- `Migrations` (código auto-generado)
- `Views` (Razor, HTML)

### Ejemplo de salida en consola

```
========================================
 Ejecutando tests con cobertura...
========================================

Passed!  - Failed: 0, Passed: XX, Skipped: 0, Total: XX

========================================
 Generando reporte HTML de cobertura...
========================================

  Line coverage:   95.2%
  Branch coverage: 88.1%

========================================
 RESULTADOS
========================================
```

### ¿Dónde está el reporte?

Después de ejecutar el script, el reporte se encuentra en:

```
FerreteriaMVC/coverage/index.html
```

Si no se abre automáticamente, abre ese archivo manualmente en tu navegador.


---

## Paso 10: Detener la aplicación

Para detener el servidor, presiona `Ctrl + C` en la terminal donde se está ejecutando.

---

## 🔧 Solución de Problemas

### Error: "No se reconoce 'dotnet' como comando"

**Causa**: El .NET 8 SDK no está instalado o no está en el PATH.

**Solución**:
1. Instala el SDK siguiendo el Paso 1
2. Cierra y vuelve a abrir PowerShell
3. Si no funciona, reinicia tu computadora

---

### Error: "A network-related or instance-specific error occurred while establishing a connection to SQL Server"

**Causa**: SQL Server no está corriendo o no es accesible.

**Solución**:
1. Abre `services.msc` (Win + R → services.msc)
2. Busca **"SQL Server (MSSQLSERVER)"**
3. Asegúrate de que está **Iniciado** (clic derecho → Iniciar)
4. Verifica conectándote desde SSMS con Server: `.` y Windows Authentication

---

### Error: "Login failed for user '...'"

**Causa**: Problemas con la autenticación.

**Solución**:
- Verifica que en `appsettings.json` el connection string sea:
  ```json
  "Server=.;Database=FerreteriaMVC;Trusted_Connection=true;TrustServerCertificate=true;"
  ```
- NO debe tener `User Id=sa` ni `Password=...` (usamos Windows Authentication)

---

### Error: "The certificate chain was issued by an authority that is not trusted"

**Causa**: Certificado SSL de SQL Server.

**Solución**: Asegúrate de que el connection string incluya `TrustServerCertificate=true;`

---

### Error al compilar: "The SDK 'Microsoft.NET.Sdk.Web' not found"

**Causa**: No está instalado el .NET 8 SDK o se instaló solo el Runtime.

**Solución**: Descarga e instala el **SDK** (no el Runtime) desde https://dotnet.microsoft.com/download/dotnet/8.0

---

### La base de datos no se crea automáticamente

**Causa**: Posible error de conexión silencioso.

**Solución**:
1. Ejecuta la app con `dotnet run` y observa los logs en la consola
2. Busca errores relacionados con "Database" o "SqlServer"
3. Verifica que puedes conectarte desde SSMS con los mismos datos

---

### ¿Cómo eliminar la base de datos y empezar de cero?

Si necesitas recrear la base de datos desde cero:

1. Abre **SSMS**
2. Clic derecho en la BD **FerreteriaMVC** → **Eliminar**
3. Marca **"Cerrar conexiones existentes"** → **Aceptar**
4. Vuelve a ejecutar `dotnet run` (la app la recrea automáticamente)

O desde una consulta SQL:

```sql
USE master;
ALTER DATABASE FerreteriaMVC SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE FerreteriaMVC;
```

---

## 📊 Resumen de Configuración

| Parámetro | Valor |
|-----------|-------|
| **Framework** | .NET 8.0 |
| **Servidor SQL** | `.` (instancia MSSQLSERVER local) |
| **Base de datos** | FerreteriaMVC |
| **Autenticación** | Windows Authentication |
| **Connection String** | `Server=.;Database=FerreteriaMVC;Trusted_Connection=true;TrustServerCertificate=true;` |
| **URL (HTTPS)** | https://localhost:5001 |
| **URL (HTTP)** | http://localhost:5000 |
| **Admin Email** | admin@ferreteria.com |
| **Admin Password** | Admin@123456 |
