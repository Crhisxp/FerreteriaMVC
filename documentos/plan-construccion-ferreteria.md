# 🔨 Plan de Construcción — Ferretería Web

> **Stack**: .NET 8 · ASP.NET Core MVC · EF Core · SQL Server · Razor Views  
> **Desarrollador**: 1 persona + asistencia IA  
> **Tipo**: Proyecto académico con fecha de examen  
> **Meta de cobertura**: ≥ 95% en línea (Services + Controllers)

---

## 1. Stack Tecnológico

| Capa | Tecnología | Justificación |
|------|-----------|---------------|
| **Backend** | ASP.NET Core 8 MVC | Experiencia previa, patrón MVC nativo |
| **ORM** | Entity Framework Core 8 | Migraciones, LINQ, soporte SQL Server |
| **Base de Datos** | SQL Server (local + SSMS) | Experiencia en clase, backup nativo, robusto |
| **Frontend** | Razor Views + Bootstrap 5 + JS | Integrado con .NET, rápido de desarrollar |
| **Autenticación** | ASP.NET Core Identity | Roles, claims, hash de contraseñas |
| **Logging** | Serilog | Simple inicialmente, escala a logs estructurados |
| **Testing** | xUnit + Moq + Coverlet | Experiencia con Moq en clase, Coverlet para cobertura |
| **Cobertura** | Coverlet + ReportGenerator | Gate de 95% en línea |
| **Control versiones** | Git + GitHub | Estándar de la industria |
| **Despliegue** | Local / Azure (opcional) | Local para examen, Azure free tier si se necesita |

---

## 2. Arquitectura del Sistema

### 2.1 Patrón: MVC en Capas (Monolito Modular)

```
┌─────────────────────────────────────────────────┐
│              CLIENTE (Navegador)                 │
└──────────────────────┬──────────────────────────┘
                       │ HTTP/HTTPS
┌──────────────────────▼──────────────────────────┐
│              ASP.NET Core 8 MVC                  │
│                                                  │
│  [Presentación] Razor Views · Bootstrap 5        │
│        ↓                                         │
│  [Controladores] Admin / Tienda Controllers      │
│        ↓                                         │
│  [Servicios] Lógica de negocio + Validaciones    │
│        ↓                                         │
│  [Datos] AppDbContext · EF Core · Migraciones    │
│                                                  │
│  [Transversal] Serilog · Identity · AntiForgery  │
└──────────────────────┬──────────────────────────┘
                       │
          ┌────────────▼────────────┐
          │   SQL Server (Local)    │
          └─────────────────────────┘
```

### 2.2 Áreas de la Aplicación

| Área | Ruta | Roles | Descripción |
|------|------|-------|-------------|
| **Admin** | `/Admin/*` | Admin, Vendedor, Almacenero | Dashboard, CRUD, compras, ventas, reportes |
| **Tienda** | `/` | Cliente y público | Catálogo, carrito, pedidos |

---

## 3. Estructura del Proyecto

```
FerreteriaMVC/
├── FerreteriaMVC.sln
├── src/
│   └── FerreteriaMVC.Web/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── Models/
│       │   ├── Producto.cs, Categoria.cs, Proveedor.cs
│       │   ├── Compra.cs, DetalleCompra.cs
│       │   ├── Venta.cs, DetalleVenta.cs
│       │   ├── Pedido.cs, DetallePedido.cs
│       │   └── ApplicationUser.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   ├── Configurations/        # Fluent API
│       │   └── Migrations/
│       ├── Services/
│       │   ├── Interfaces/            # IProductoService, IVentaService, etc.
│       │   ├── ProductoService.cs
│       │   ├── CompraService.cs
│       │   ├── VentaService.cs
│       │   ├── CarritoService.cs
│       │   └── ReporteService.cs
│       ├── Areas/Admin/
│       │   ├── Controllers/           # Dashboard, Productos, Compras, Ventas, etc.
│       │   └── Views/
│       ├── Controllers/               # Home, Catalogo, Carrito, Pedido, Account
│       ├── Views/
│       │   ├── Shared/ (_Layout, _LayoutTienda, _LoginPartial)
│       │   └── Home/, Catalogo/, Carrito/, Pedido/
│       ├── ViewModels/Admin/ y Tienda/
│       ├── Validators/                # Validaciones de uploads y entrada
│       └── wwwroot/ (css, js, images, lib)
│
└── tests/
    └── FerreteriaMVC.Tests/
        ├── Unit/
        │   ├── Services/              # Tests unitarios con Moq
        │   └── Controllers/
        └── Integration/               # Tests con SQL Server real
            └── Services/
```

---

## 4. Diseño de Base de Datos

### 4.1 Tablas Principales

**Categoria**: Id(PK), Nombre(100,Unique), Descripcion(250), Activo(bool)

**Producto**: Id(PK), Codigo(50,Unique), Nombre(200), Descripcion(500), ImagenUrl(500), PrecioCompra(decimal), PrecioVenta(decimal), Stock(int≥0), StockMinimo(int≥0), CategoriaId(FK), Activo(bool), CreatedAt(datetime)

**Proveedor**: Id(PK), Nombre(200), RUC(20,Unique), Direccion(300), Telefono(20), Email(100), Activo(bool)

**Compra**: Id(PK), Fecha, ProveedorId(FK), Total(decimal), Observaciones(500)

**DetalleCompra**: Id(PK), CompraId(FK), ProductoId(FK), Cantidad(int>0), PrecioUnitario(decimal), Subtotal(decimal)

**Venta**: Id(PK), Fecha, UsuarioId(FK→User), Subtotal, Impuesto, Total, TipoComprobante(20), NumeroComprobante(30)

**DetalleVenta**: Id(PK), VentaId(FK), ProductoId(FK), Cantidad(int>0), PrecioUnitario, Subtotal

**Pedido**: Id(PK), Fecha, ClienteId(FK→User), Total, Estado(20), FechaEntrega(nullable)

**DetallePedido**: Id(PK), PedidoId(FK), ProductoId(FK), Cantidad(int>0), PrecioUnitario, Subtotal

### 4.2 Estados del Pedido

```
Pendiente → Confirmado → Preparado → Entregado
    └──→ Cancelado
```

---

## 5. Fases de Desarrollo (Priorizadas)

> Cada fase se construye sobre la anterior. Fases 1-5 = sistema funcional mínimo.

---

### FASE 1: Fundamentos ⭐ CRÍTICA (1-2h)

| Tarea | Detalle |
|-------|---------|
| Crear solución .NET 8 | `dotnet new mvc`, estructura de carpetas |
| Configurar EF Core + SQL Server | `Microsoft.EntityFrameworkCore.SqlServer`, connection string local |
| Crear entidades (Models) | Todas las tablas listadas en sección 4 |
| Configurar AppDbContext | Fluent API, relaciones, índices, seeds |
| Migración inicial | `dotnet ef migrations add Init` → `dotnet ef database update` |
| ASP.NET Identity | ApplicationUser, roles (Admin, Vendedor, Almacenero, Cliente) |
| Seed datos iniciales | Admin default, categorías, roles |
| Configurar Area Admin | Routing de áreas |
| Configurar Serilog | Console + File sink, log de requests |

**Entregable**: Proyecto compilando, BD en SQL Server con tablas, admin funcional, logs activos.

---

### FASE 2: Autenticación y Autorización ⭐ CRÍTICA (1-2h)

| Tarea | Detalle |
|-------|---------|
| Login / Register | Identity pages con validación |
| Roles y permisos | `[Authorize(Roles = "Admin")]` en Admin controllers |
| Políticas de contraseña | Mínimo 8 chars, mayúscula, número, caracter especial |
| Layout diferenciado | Admin (sidebar) vs Tienda (navbar público) |
| Gestión de usuarios (Admin) | CRUD usuarios, asignar roles |
| Redirección por rol | Admin→Dashboard, Cliente→Catálogo |
| AntiForgery tokens | `[ValidateAntiForgeryToken]` en todos los POST |

**Entregable**: Login funcional con roles y seguridad básica.

---

### FASE 3: Productos e Inventario ⭐ ALTA (2-3h)

| Tarea | Detalle |
|-------|---------|
| CRUD Categorías | Crear, editar, listar, desactivar |
| CRUD Productos | Paginación, filtros, desactivar |
| Búsqueda y filtros | Por nombre, código, categoría, stock |
| Upload de imágenes | Validar tipo (jpg/png/webp), tamaño máx 2MB, guardar en wwwroot/images |
| Alerta stock mínimo | Visual cuando stock ≤ stockMínimo |
| ProductoService | Validar código único, stock ≥ 0 |

**Entregable**: CRUD productos con imágenes y alertas.

---

### FASE 4: Compras (Proveedores) ⭐ ALTA (2-3h)

| Tarea | Detalle |
|-------|---------|
| CRUD Proveedores | Datos de contacto, RUC |
| Registro de Compras | Formulario dinámico, selección proveedor + productos |
| Detalle de Compra | Líneas: producto, cantidad, precio, subtotal |
| Actualización stock | Compra confirmada → stock += cantidad |
| Historial compras | Filtros por fecha y proveedor |
| CompraService | Totales, validación, transacción atómica con `SaveChanges` |

**Entregable**: Compras que actualizan inventario.

---

### FASE 5: Ventas (Interno) ⭐ ALTA (2-3h)

| Tarea | Detalle |
|-------|---------|
| Registro Ventas | Buscar producto, agregar detalle, calcular total |
| Control de stock | Rechazar si stock insuficiente |
| Descuento stock | Venta confirmada → stock -= cantidad |
| Comprobante simple | Vista imprimible (boleta/factura) |
| Historial ventas | Filtros por fecha, vendedor |
| VentaService | Validar stock, impuestos, transacción |

**Entregable**: Ventas con control de stock.

---

### FASE 6: Catálogo y Carrito (Cliente) 🟡 MEDIA (3-4h)

| Tarea | Detalle |
|-------|---------|
| Landing Tienda | Productos destacados, categorías |
| Catálogo | Grid con imagen, nombre, precio, agregar |
| Búsqueda pública | Por nombre, categoría, precio |
| Detalle producto | Descripción, precio, stock |
| Carrito (Session) | Agregar, quitar, cantidad, total |
| Crear pedido | Carrito → Pedido "Pendiente" |
| Mis pedidos | Estado de pedidos del cliente |

**Entregable**: Tienda con catálogo, carrito y pedidos.

---

### FASE 7: Gestión Pedidos (Admin) 🟡 MEDIA (1-2h)

| Tarea | Detalle |
|-------|---------|
| Lista pedidos | Todos los pedidos con estado |
| Cambiar estado | Pendiente→Confirmado→Preparado→Entregado / Cancelado |
| Stock en confirmación | Confirmar → descontar stock |
| Badge pendientes | Notificación visual en dashboard |

**Entregable**: Ciclo de vida de pedidos.

---

### FASE 8: Dashboard y Reportes 🟡 MEDIA (2-3h)

| Tarea | Detalle |
|-------|---------|
| Dashboard | Cards: productos, stock bajo, ventas hoy, pedidos pendientes |
| Gráficos | Chart.js: ventas por mes, más vendidos |
| Reporte ventas | Filtro fechas, imprimir |
| Reporte inventario | Stock bajo, valor total |
| Reporte compras | Por proveedor, gasto mensual |

**Entregable**: Dashboard con métricas y reportes.

---

### FASE 9: UI/UX 🟢 NORMAL (2-3h)

| Tarea | Detalle |
|-------|---------|
| Tema Admin | Dark sidebar, iconos Bootstrap Icons |
| Tema Tienda | Landing atractiva, cards responsivas |
| Micro-animaciones | Hover, spinners, toasts |
| Responsividad | Mobile y tablet |
| Feedback | Alertas éxito/error en todas las operaciones |

**Entregable**: Interfaz pulida.

---

### FASE 10: Pruebas y Cobertura 95% 🟢 NORMAL (3-4h)

> Ver sección 6 para la estrategia completa de pruebas.

| Tarea | Detalle |
|-------|---------|
| Pruebas unitarias (Moq) | Services: Producto, Venta, Compra, Carrito, Reporte |
| Pruebas unitarias (Controllers) | Verificar respuestas, redirects, ModelState |
| Pruebas de integración | SQL Server real: flujos compra→stock, venta→stock |
| Configurar Coverlet | Threshold 95% línea, excluir Views/Migrations/Program |
| ReportGenerator | HTML report de cobertura |
| Casos documentados | Tabla: ID, descripción, datos, esperado vs obtenido |
| Pruebas seguridad | Rutas admin sin rol → 403 |

**Entregable**: 95% cobertura + documento de pruebas con evidencias.

---

### FASE 11: Despliegue 🟢 NORMAL (1-2h)

| Tarea | Detalle |
|-------|---------|
| **Opción A: Local** | SQL Server local + `dotnet run`, presentar desde tu PC |
| **Opción B: Azure** | Azure SQL free (32GB) + Azure App Service free |
| Backup de BD | Script `BACKUP DATABASE` + restauración documentada |
| Migraciones por entorno | `appsettings.Development.json` vs `appsettings.Production.json` |

**Entregable**: App funcionando (local o URL pública).

---

## 6. Estrategia de Pruebas y Cobertura 95%

### 6.1 Métrica y Alcance

| Parámetro | Valor |
|-----------|-------|
| **Métrica** | Cobertura de **línea** (line coverage) |
| **Objetivo** | ≥ 95% |
| **Incluye** | `Services/`, `Controllers/`, `Areas/Admin/Controllers/`, `Validators/` |
| **Excluye** | `Views/`, `Migrations/`, `Program.cs`, `Data/Configurations/`, `wwwroot/` |

### 6.2 Tooling

```xml
<!-- En FerreteriaMVC.Tests.csproj -->
<PackageReference Include="xunit" Version="2.*" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
<PackageReference Include="Moq" Version="4.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.*" />
<PackageReference Include="coverlet.collector" Version="6.*" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
```

### 6.3 Comandos de Cobertura

```bash
# Ejecutar tests con cobertura
dotnet test --collect:"XPlat Code Coverage" \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=cobertura \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Exclude="[*]FerreteriaMVC.Web.Migrations.*,[*]FerreteriaMVC.Web.Views.*,[*]FerreteriaMVC.Web.Program"

# Generar reporte HTML
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html

# Gate: fallar si < 95%
dotnet test /p:CollectCoverage=true /p:Threshold=95 /p:ThresholdType=line \
  /p:ExcludeByFile="**/Migrations/**,**/Views/**" \
  /p:Exclude="[*]FerreteriaMVC.Web.Program"
```

### 6.4 Tipos de Pruebas

**Unitarias (Moq + InMemory) — cubren lógica de negocio:**

| Servicio | Tests ejemplo |
|----------|---------------|
| ProductoService | Crear producto válido, código duplicado rechazado, stock no negativo |
| VentaService | Venta exitosa descuenta stock, venta sin stock rechazada, cálculo impuestos |
| CompraService | Compra incrementa stock, transacción atómica, total calculado |
| CarritoService | Agregar/quitar items, validar stock al confirmar, total correcto |
| ReporteService | Ventas por rango de fechas, productos más vendidos, stock bajo |

**Integración (SQL Server real) — cubren queries EF Core:**

| Flujo | Validación |
|-------|-----------|
| Compra completa | Proveedor + productos → stock actualizado en BD real |
| Venta completa | Stock descontado, comprobante generado |
| Pedido completo | Crear → Confirmar → stock descontado → Entregar |
| Cancelación | Pedido cancelado → stock devuelto |

**Configuración para integración con SQL Server:**

```csharp
// TestDbContextFactory.cs
public static AppDbContext CreateSqlServerContext()
{
    var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FerreteriaTests;Trusted_Connection=true;")
        .Options;
    var context = new AppDbContext(options);
    context.Database.EnsureCreated();
    return context;
}
```

---

## 7. Seguridad y Validaciones

### 7.1 Autenticación y Acceso

| Control | Implementación |
|---------|---------------|
| Contraseñas | Mínimo 8 chars, 1 mayúscula, 1 número, 1 especial (Identity config) |
| Lockout | 5 intentos fallidos → bloqueo 15 min |
| AntiForgery | `[ValidateAntiForgeryToken]` en todos los formularios POST |
| Autorización rutas | `[Authorize(Roles = "Admin")]` en Admin area |
| Sesiones | Cookie segura, HttpOnly, SameSite=Strict |

### 7.2 Validación de Uploads

```csharp
// Validators/ImageValidator.cs
public static class ImageValidator
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

    public static bool IsValid(IFormFile file, out string error)
    {
        error = string.Empty;
        if (file.Length > MaxFileSize) { error = "Imagen excede 2MB"; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) { error = "Tipo no permitido"; return false; }
        // Validar magic bytes del archivo (no confiar solo en extensión)
        return true;
    }
}
```

### 7.3 Validación de Entrada

| Regla | Dónde |
|-------|-------|
| Data Annotations en Models | `[Required]`, `[StringLength]`, `[Range]` |
| Validación servidor siempre | Nunca confiar solo en JS del cliente |
| Sanitización | `HtmlEncoder` para prevenir XSS en salidas |
| SQL Injection | EF Core parametriza automáticamente (no usar SQL raw) |

---

## 8. Operaciones y Logging

### 8.1 Serilog (Simple → Escalable)

**Configuración inicial (simple):**

```csharp
// Program.cs
builder.Host.UseSerilog((ctx, config) => config
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/ferreteria-.log", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext());
```

```json
// appsettings.json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning"
      }
    }
  }
}
```

**Escala a:** Serilog.Sinks.Seq, Serilog.Sinks.Elasticsearch si se necesita monitoreo avanzado.

### 8.2 Manejo de Errores

| Escenario | Implementación |
|-----------|---------------|
| Errores no manejados | Middleware `UseExceptionHandler("/Error")` + logging |
| Errores de negocio | Excepciones custom: `StockInsuficienteException`, `ProductoDuplicadoException` |
| Página 404 | `UseStatusCodePagesWithReExecute("/Error/{0}")` |
| Errores de BD | Try-catch en Services, log + mensaje amigable |

### 8.3 Backups de SQL Server

```sql
-- Backup completo
BACKUP DATABASE FerreteriaMVC
TO DISK = 'C:\Backups\FerreteriaMVC_full.bak'
WITH FORMAT, INIT, NAME = 'FerreteriaMVC-Full';

-- Restaurar
RESTORE DATABASE FerreteriaMVC
FROM DISK = 'C:\Backups\FerreteriaMVC_full.bak'
WITH REPLACE;
```

### 8.4 Migraciones entre Entornos

```
appsettings.json                 ← Configuración base
appsettings.Development.json     ← SQL Server local (localdb)
appsettings.Production.json      ← SQL Server remoto (Azure SQL)
```

```bash
# Aplicar migraciones en producción
dotnet ef database update --connection "Server=prod;..."
```

---

## 9. Reglas de Negocio

| # | Regla |
|---|-------|
| RN1 | Stock nunca negativo |
| RN2 | Compra confirmada → stock += cantidad |
| RN3 | Venta sin stock suficiente → rechazar |
| RN4 | Pedido confirmado → descontar stock |
| RN5 | Pedido cancelado (si confirmado) → devolver stock |
| RN6 | Producto desactivado → no aparece en catálogo |
| RN7 | Solo Admin gestiona usuarios y reportes |
| RN8 | Contraseñas hasheadas (Identity) |
| RN9 | Código de producto único |
| RN10 | PrecioVenta > PrecioCompra |

---

## 10. Paquetes NuGet

```xml
<!-- Web Project -->
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="8.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.*" />
<PackageReference Include="Serilog.AspNetCore" Version="8.*" />
<PackageReference Include="Serilog.Sinks.File" Version="5.*" />

<!-- Test Project -->
<PackageReference Include="xunit" Version="2.*" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
<PackageReference Include="Moq" Version="4.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.*" />
<PackageReference Include="coverlet.collector" Version="6.*" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
```

---

## 11. Resumen de Prioridades

| Prioridad | Fases | Horas | Resultado |
|-----------|-------|-------|-----------|
| 🔴 Crítica | 1, 2 | 2-4h | App base con auth y logging |
| 🟠 Alta | 3, 4, 5 | 6-9h | Inventario, compras, ventas |
| 🟡 Media | 6, 7, 8 | 6-9h | Tienda cliente + reportes |
| 🟢 Normal | 9, 10, 11 | 6-9h | UI, pruebas 95%, despliegue |
| **Total** | **1-11** | **~20-31h** | **Sistema completo** |

> **ADVERTENCIA**: Para el examen, prioriza fases 1-5 (sistema funcional). Luego fases 6-8. Deja 9-11 para el final. La fase 10 (pruebas 95%) requiere que los servicios estén terminados.

---

## 12. Checklist de Entregables Académicos

- [ ] Documento de análisis (requisitos funcionales y no funcionales)
- [ ] Diagramas UML (casos de uso, clases, secuencia)
- [ ] Diagrama entidad-relación
- [ ] Código fuente en Git
- [ ] Capturas de pantalla de interfaces
- [ ] Reporte de cobertura ≥ 95% (HTML de ReportGenerator)
- [ ] Documento de pruebas con casos y resultados
- [ ] App funcionando (local o URL pública)
- [ ] Manual breve de usuario (recomendado)
