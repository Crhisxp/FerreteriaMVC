# 🔨 FerreteriaMVC — Sistema Web de Ferretería

> **Aplicación web para la gestión integral de una ferretería**: inventario, compras, ventas, pedidos y catálogo público.

---

## 📋 Descripción

FerreteriaMVC es una aplicación web desarrollada con **ASP.NET Core 8 MVC** que permite gestionar las operaciones de una ferretería a través de dos interfaces:

- **Panel Administrador** (`/Admin/*`): Dashboard, gestión de productos, categorías, proveedores, compras, ventas, pedidos, usuarios y reportes.
- **Tienda Pública** (`/`): Catálogo de productos, carrito de compras, sistema de pedidos para clientes.

### Roles del sistema

| Rol | Acceso |
|-----|--------|
| **Admin** | Acceso total: dashboard, CRUD, compras, ventas, reportes, gestión de usuarios |
| **Vendedor** | Registro de ventas, consulta de stock |
| **Almacenero** | Gestión de inventario, registro de compras |
| **Cliente** | Catálogo público, carrito, pedidos |

---

## 🛠️ Stack Tecnológico

| Capa | Tecnología | Versión |
|------|-----------|---------|
| **Backend** | ASP.NET Core MVC | 8.0 |
| **ORM** | Entity Framework Core | 8.0.11 |
| **Base de Datos** | SQL Server (Windows Auth) | Local |
| **Frontend** | Razor Views + Bootstrap 5 | — |
| **Autenticación** | ASP.NET Core Identity | 8.0.11 |
| **Logging** | Serilog (Console + File) | 8.0.3 |
| **Testing** | xUnit + Moq + Coverlet | — |

---

## 📦 Paquetes NuGet

### Proyecto Web (`FerreteriaMVC.Web`)

```
Microsoft.EntityFrameworkCore                    8.0.11
Microsoft.EntityFrameworkCore.SqlServer          8.0.11
Microsoft.EntityFrameworkCore.Tools              8.0.11
Microsoft.EntityFrameworkCore.Design             8.0.11
Microsoft.AspNetCore.Identity.EntityFrameworkCore 8.0.11
Microsoft.AspNetCore.Identity.UI                 8.0.11
Serilog.AspNetCore                               8.0.3
Serilog.Sinks.File                               6.0.0
```

### Proyecto de Pruebas (`FerreteriaMVC.Tests`)

```
xunit                                            2.9.2
xunit.runner.visualstudio                        2.8.2
Moq                                              4.20.72
Microsoft.EntityFrameworkCore.InMemory            8.0.11
Microsoft.NET.Test.Sdk                           17.11.1
coverlet.collector                               6.0.2
```

---

## 📁 Estructura del Proyecto

```
FerreteriaMVC/
├── FerreteriaMVC.sln                    # Solución Visual Studio
├── README.md                            # Este archivo
├── Documentos/
│   ├── informe-ferreteria-web.md        # Informe académico del proyecto
│   ├── plan-construccion-ferreteria.md  # Plan de construcción detallado
│   └── GUIA-INSTALACION.md             # ⭐ Guía paso a paso de instalación
│
├── src/
│   └── FerreteriaMVC.Web/
│       ├── Program.cs                   # Punto de entrada, configuración DI
│       ├── appsettings.json             # Configuración (connection string)
│       ├── Models/                      # Entidades del dominio
│       │   ├── ApplicationUser.cs       # Usuario con Identity + campos extra
│       │   ├── Producto.cs, Categoria.cs, Proveedor.cs
│       │   ├── Compra.cs, DetalleCompra.cs
│       │   ├── Venta.cs, DetalleVenta.cs
│       │   └── Pedido.cs, DetallePedido.cs
│       ├── Data/
│       │   ├── AppDbContext.cs           # DbContext con Fluent API
│       │   └── DbSeeder.cs              # Seed de roles y admin
│       ├── Services/                    # Lógica de negocio
│       │   ├── Interfaces/              # Contratos de servicios
│       │   ├── ProductoService.cs
│       │   ├── CategoriaService.cs
│       │   ├── ProveedorService.cs
│       │   ├── CompraService.cs
│       │   ├── VentaService.cs
│       │   ├── CarritoService.cs
│       │   ├── PedidoService.cs
│       │   └── ReporteService.cs
│       ├── Controllers/                 # Controladores de tienda pública
│       │   ├── HomeController.cs
│       │   ├── AccountController.cs
│       │   ├── CatalogoController.cs
│       │   ├── CarritoController.cs
│       │   └── PedidoController.cs
│       ├── Areas/Admin/
│       │   ├── Controllers/             # Controladores del panel admin
│       │   └── Views/                   # Vistas del panel admin
│       ├── Views/                       # Vistas de la tienda
│       ├── ViewModels/                  # ViewModels para las vistas
│       ├── Validators/                  # Validaciones de uploads
│       └── wwwroot/                     # Archivos estáticos (CSS, JS, imágenes)
│
└── tests/
    └── FerreteriaMVC.Tests/
        ├── Unit/                        # Pruebas unitarias con Moq
        └── Helpers/                     # Utilidades para tests
```

---

## 🚀 Instalación Rápida

> 📖 Para instrucciones detalladas paso a paso, ver [GUIA-INSTALACION.md](Documentos/GUIA-INSTALACION.md)

### Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (instancia local MSSQLSERVER) + SSMS
- Git (opcional)

### Pasos

```powershell
# 1. Clonar el repositorio
git clone <url-del-repositorio>
cd FerreteriaMVC

# 2. Restaurar paquetes
dotnet restore

# 3. Ejecutar la aplicación (crea la BD automáticamente)
cd src\FerreteriaMVC.Web
dotnet run
```

La aplicación estará disponible en: **https://localhost:5001** o **http://localhost:5000**

---

## 🔐 Credenciales de Prueba

La aplicación crea automáticamente un usuario administrador al iniciar por primera vez:

| Campo | Valor |
|-------|-------|
| **Email** | `admin@ferreteria.com` |
| **Contraseña** | `Admin@123456` |
| **Rol** | Admin |

---

## 🗄️ Base de Datos

- **Motor**: SQL Server (instancia MSSQLSERVER)
- **Autenticación**: Windows Authentication (`Trusted_Connection=true`)
- **Nombre de BD**: `FerreteriaMVC`
- **Creación**: Automática al ejecutar la app por primera vez (`EnsureCreated()`)

### Tablas principales

| Tabla | Descripción |
|-------|------------|
| `Categorias` | Categorías de productos (8 precargadas) |
| `Productos` | Catálogo de productos con stock |
| `Proveedores` | Datos de proveedores |
| `Compras` / `DetallesCompra` | Registro de compras a proveedores |
| `Ventas` / `DetallesVenta` | Registro de ventas |
| `Pedidos` / `DetallesPedido` | Pedidos de clientes |
| `AspNetUsers` | Usuarios (Identity) |
| `AspNetRoles` | Roles del sistema |

---

## 🧪 Pruebas

```powershell
# Ejecutar pruebas
dotnet test

# Ejecutar con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

---

## 📄 Licencia

Proyecto académico — Universidad Nacional de San Cristóbal de Huamanga (UNSCH).
