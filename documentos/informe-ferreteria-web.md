# Análisis, diseño, implementación y pruebas de una aplicación web para ferretería

## Resumen ejecutivo

Este documento desarrolla una guía completa para construir una aplicación web de ferretería con dos vistas principales: una para administrador (gestión de inventario, ventas, compras, usuarios) y otra para usuario/cliente (búsqueda de productos, carrito, pedidos). Se estructura siguiendo el ciclo de vida del desarrollo de software (SDLC): análisis de requisitos, diseño, implementación y pruebas, alineado con modelos clásicos como cascada.[^1][^2][^3][^4][^5]

***

## 1. Contexto del proyecto

Una ferretería necesita controlar productos, stock, compras a proveedores y ventas a clientes, evitando pérdidas por descontrol de inventario. Un sistema web centralizado permite acceso desde distintos dispositivos, facilita la actualización en tiempo real del inventario y mejora la toma de decisiones.[^2][^4][^6]

La aplicación propuesta tendrá roles diferenciados: administrador (u otros roles internos como vendedor, almacenista) y usuario/cliente (que consulta catálogo y realiza pedidos). Esto exige requisitos claros de seguridad, permisos y usabilidad.[^7][^2]

***

## 2. Ciclo de vida: fases clave

El desarrollo se organiza en cuatro grandes bloques que el docente te ha pedido: análisis, diseño, implementación y pruebas, que forman parte del SDLC. En modelos como cascada, estas fases se realizan de forma secuencial; en enfoques ágiles se iteran, pero el contenido conceptual es similar.[^8][^3][^5][^9][^1]

Para un trabajo académico es habitual documentar cada fase con: objetivos, actividades, artefactos (diagramas, código, casos de prueba) y resultados esperados.[^5][^8]

***

## 3. Análisis del sistema

### 3.1 Objetivos del sistema

El objetivo general es diseñar e implementar una aplicación web que permita gestionar eficientemente el inventario y las operaciones de una ferretería, reduciendo errores manuales y mejorando el servicio al cliente. Objetivos específicos típicos incluyen automatizar registros de productos, controlar stock, registrar compras y ventas, y generar reportes básicos.[^4][^10][^2]

Definir objetivos claros se alinea con la gestión de requisitos recomendada por estándares como IEEE, donde un requisito es una condición o capacidad necesaria para resolver un problema o lograr una meta.[^11]

### 3.2 Actores del sistema

Actores típicos para una ferretería web son:[^2][^7]

- Administrador: configura el sistema, gestiona usuarios, visualiza reportes globales.
- Vendedor/Empleado: registra ventas, consulta stock, genera boletas o comprobantes.
- Almacenero: registra entradas y salidas de inventario, actualiza existencias físicas.
- Cliente/Usuario web: navega el catálogo, crea pedidos o reservas, consulta disponibilidad.

Se pueden añadir otros actores como Proveedor si se desea que el sistema reciba pedidos de reposición, según alcance académico.[^2]

### 3.3 Requisitos funcionales

Los requisitos funcionales describen lo que el sistema debe hacer: acciones, comportamientos e interacciones con los actores. Para una ferretería se han documentado ejemplos en proyectos similares (sistemas de control de ferretería e inventario).[^12][^13][^10][^11]

Ejemplos de requisitos funcionales para tu sistema:

- RF1: Gestionar productos (crear, editar, desactivar productos con código, nombre, categoría, stock, precios de compra/venta).
- RF2: Gestionar categorías de productos (crear, editar, asignar productos a categorías).
- RF3: Gestionar proveedores (registrar datos de contacto, historial de compras).[^2]
- RF4: Registrar compras a proveedores (fecha, proveedor, productos, cantidades, costo total) y actualizar automáticamente el stock.[^2]
- RF5: Registrar ventas a clientes (contado o crédito), generando comprobantes y descontando stock.[^10][^2]
- RF6: Gestionar usuarios y roles (administrador, vendedor, almacenero, cliente) con distintos permisos.[^11]
- RF7: Mostrar catálogo de productos al usuario (búsqueda, filtrado por categoría, ordenamiento por precio o nombre).[^7]
- RF8: Carrito de compras y creación de pedidos por parte del cliente (agregar, quitar productos, confirmar pedido).[^7]
- RF9: Consultar estado de pedidos (pendiente, preparado, entregado, cancelado) tanto para administrador como para cliente.[^7]
- RF10: Generar reportes básicos (ventas por día/mes, productos más vendidos, stock mínimo).[^6][^2]

### 3.4 Requisitos no funcionales

Los requisitos no funcionales describen cómo debe comportarse el sistema respecto a rendimiento, seguridad, usabilidad, escalabilidad, etc. Son críticos para garantizar una experiencia confiable y eficiente.[^12][^11]

Ejemplos de requisitos no funcionales para la aplicación de ferretería:[^12][^11]

- RNF1 (Seguridad): El sistema debe requerir autenticación para acceder al panel de administrador y cifrar las contraseñas en la base de datos.
- RNF2 (Rendimiento): Las páginas clave (catálogo, carrito) deben cargar en menos de 3 segundos bajo carga normal.
- RNF3 (Disponibilidad): El sistema debe estar disponible al menos el 95% del horario laboral de la ferretería.
- RNF4 (Usabilidad): La interfaz debe ser intuitiva y accesible, permitiendo a nuevos usuarios aprender a usar el sistema en menos de 30 minutos.[^7]
- RNF5 (Escalabilidad): La arquitectura debe permitir añadir nuevas funcionalidades (por ejemplo, módulo de facturación electrónica) sin reescribir todo el sistema.[^9]
- RNF6 (Mantenibilidad): El código debe seguir buenas prácticas de arquitectura y estar documentado para facilitar correcciones y mejoras.[^8]

### 3.5 Casos de uso principales

Los casos de uso permiten describir escenarios de interacción entre actores y sistema. Para la aplicación de ferretería, casos de uso centrales incluyen:[^5][^8]

- CU1: Administrar productos.
- CU2: Registrar compra de productos.
- CU3: Registrar venta a cliente.
- CU4: Gestionar usuarios y roles.
- CU5: Consultar inventario y reportes.
- CU6: Navegar catálogo y buscar productos.
- CU7: Crear y confirmar pedido (cliente).
- CU8: Revisar estado de pedido.

Estos casos de uso se pueden representar en diagramas UML de casos de uso, mostrando actores y relaciones con cada caso.[^8]

***

## 4. Diseño del sistema

### 4.1 Arquitectura general

Muchos sistemas de inventario web adoptan una arquitectura multicapa: presentación (frontend), lógica de negocio (backend) y persistencia de datos (base de datos). Esta separación facilita la mantenibilidad, la escalabilidad y la reutilización de componentes.[^9][^5][^8][^2]

Para la ferretería, se puede usar un patrón Modelo–Vista–Controlador (MVC) o una variante similar (por ejemplo, controladores REST + frontend separado), lo cual es común en aplicaciones de inventario y comercio.[^2][^7]

### 4.2 Módulos funcionales

Con base en los requisitos, conviene organizar el sistema en módulos:[^10][^2]

- Módulo de autenticación y autorización: login, gestión de usuarios, roles, control de acceso.
- Módulo de productos e inventario: CRUD de productos, categorías, stock, alertas por stock mínimo.
- Módulo de compras: registro de compras, actualización de inventario, manejo de proveedores.
- Módulo de ventas/pedidos: carrito, creación de pedidos, registro de ventas, actualización de stock.[^2]
- Módulo de reportes: reportes de ventas, inventario, productos más vendidos.[^6][^2]
- Módulo de configuración: parámetros del negocio (datos de la ferretería, impuestos, etc.).

Esta modularización se refleja tanto en el diseño de la base de datos como en la organización del código.[^2]

### 4.3 Diseño de la base de datos

Los sistemas de inventario usan típicamente una base de datos relacional con tablas para productos, categorías, usuarios, roles, compras, ventas y proveedores. Este modelo relacional facilita consultas sobre stock, histórico de transacciones y reportes.[^10][^2]

Un esquema típico incluye tablas como:

- Producto (id, código, nombre, descripción, precio_compra, precio_venta, stock, id_categoria).
- Categoría (id, nombre, descripción).
- Usuario (id, nombre, email, contraseña_hash, id_rol).
- Rol (id, nombre, descripción).
- Proveedor (id, nombre, ruc, dirección, teléfono).
- Compra (id, fecha, id_proveedor, total).
- DetalleCompra (id, id_compra, id_producto, cantidad, precio_unitario).
- Venta/Pedido (id, fecha, id_cliente o id_usuario, total, estado).
- DetalleVenta (id, id_venta, id_producto, cantidad, precio_unitario).

Este tipo de estructura se utiliza en múltiples estudios y sistemas web de inventario por su claridad y soporte a reportes detallados.[^10][^2]

### 4.4 Diseño de la interfaz de usuario

En casos de estudio de aplicaciones de inventario, se enfatiza la necesidad de dashboards claros, listas de productos legibles, filtros y formularios sencillos para registros. Para tu proyecto, conviene diferenciar la vista administrador y la vista usuario.[^6][^7]

Elementos de la vista administrador:

- Panel de control con indicadores: número de productos, stock bajo, ventas recientes.[^7]
- Menús para acceder a productos, compras, ventas, usuarios, reportes.
- Tablas con paginación, filtros por categoría y estado.

Elementos de la vista usuario:

- Catálogo de productos con imagen, nombre, precio y botón “Agregar al carrito”.[^7]
- Barra de búsqueda y filtros (categoría, rango de precio).
- Vista de carrito con listado de productos, cantidades, total y botón “Confirmar pedido”.

El diseño debe ser responsivo (adaptado a escritorio y móvil) y mantener una experiencia consistente, como se recomienda en buenas prácticas de UX para inventario.[^7]

### 4.5 Diagramas UML recomendados

La fase de diseño suele incluir varios diagramas UML para documentar la solución.[^5][^8]

- Diagrama de casos de uso: ya comentado en el análisis, muestra actores y casos de uso.
- Diagramas de clases: muestran entidades como Producto, Usuario, Pedido y sus relaciones (herencia, asociación, agregación).
- Diagramas de secuencia: describen el flujo de mensajes entre objetos para casos clave (por ejemplo, “Registrar venta”, “Crear pedido”).
- Diagramas de despliegue (opcional): muestran la infraestructura (servidor web, base de datos, cliente web).

Estos diagramas ayudan a comunicar el diseño a nivel académico y facilitan la transición a la implementación.[^8]

***

## 5. Implementación

### 5.1 Elección de tecnologías

Los sistemas de inventario web se han implementado con diversos stacks como PHP/MySQL, .NET/SQL Server o JavaScript con Node y frameworks frontend. La elección depende de las competencias del equipo, los requerimientos de la institución educativa y los recursos disponibles.[^14][^6][^2]

Para un proyecto académico, suele ser suficiente un stack clásico de servidor (por ejemplo, framework MVC) más una base de datos relacional, siguiendo la estructura multicapa antes descrita.[^5][^2]

### 5.2 Estructura del proyecto

La implementación debe respetar la arquitectura de capas definida:[^8][^5]

- Capa de presentación: vistas HTML/CSS/JS o componentes de un framework (por ejemplo, React, Razor Pages, Blade).
- Capa de negocio: controladores, servicios, validaciones, reglas de negocio (por ejemplo, no permitir stock negativo, calcular totales con impuestos).[^2]
- Capa de acceso a datos: repositorios, ORM o consultas SQL directas encapsuladas.

Organizar el código por módulos (productos, compras, ventas, usuarios) mejora la mantenibilidad y el alineamiento con los requisitos.[^6][^2]

### 5.3 Funcionalidades clave a implementar

Las funcionalidades deben cubrir al menos los casos de uso principales definidos:[^7][^2]

- CRUD de productos, categorías, proveedores, usuarios.
- Mecanismo de login y gestión de sesiones, con roles.
- Registro de compras con actualización automática de inventario.
- Registro de ventas/pedidos, con control de stock y generación de comprobante simple.
- Catálogo público o protegido para clientes, con carrito de compras.
- Reportes básicos de ventas e inventario.

Es recomendable implementar primero el núcleo de inventario y ventas internas, y luego añadir la vista cliente si el tiempo lo permite.[^4][^2]

### 5.4 Buenas prácticas de codificación

Las guías sobre SDLC recomiendan seguir principios de calidad de código: modularidad, reutilización, manejo adecuado de errores y registro de logs. También es importante usar control de versiones (por ejemplo, Git) para gestionar cambios y colaborar.[^3][^8]

La validación de datos en el servidor, junto con sanitización de entradas, ayuda a prevenir errores y vulnerabilidades comunes en aplicaciones web.[^11][^5]

***

## 6. Pruebas

### 6.1 Importancia de las pruebas

La fase de pruebas verifica que el sistema cumple los requisitos especificados y ayuda a detectar defectos antes de la entrega. En el contexto del SDLC, las pruebas se planifican desde el análisis y diseño, definiendo criterios de aceptación y casos de prueba.[^3][^9][^5][^8]

En sistemas de inventario, errores en el cálculo de stock o en el registro de ventas pueden generar pérdidas económicas, por lo que las pruebas son críticas.[^4][^2]

### 6.2 Tipos de pruebas a considerar

Para una aplicación web de ferretería se recomiendan varios niveles de prueba:[^3][^5][^8]

- Pruebas unitarias: verifican funciones o métodos individuales (por ejemplo, cálculo de total de venta, actualización de stock).
- Pruebas de integración: verifican interacción entre módulos (por ejemplo, compra + inventario, venta + reportes).
- Pruebas funcionales o de sistema: validan casos de uso completos desde la perspectiva del usuario (flujo "Registrar venta", "Crear pedido").
- Pruebas de interfaz de usuario: confirman que formularios, tablas y mensajes funcionan y se muestran correctamente.[^7]
- Pruebas de rendimiento básicas: miden tiempos de respuesta en operaciones clave bajo carga ligera.

En un entorno académico, suele bastar con documentar casos de prueba manuales bien definidos y, si es posible, incluir algunos ejemplos de pruebas automatizadas.[^3][^8]

### 6.3 Diseño de casos de prueba

Cada caso de prueba debe incluir un identificador, objetivo, datos de entrada, pasos a seguir y resultado esperado. Por ejemplo, para “Registrar venta”:[^5][^8]

- CP1: Registrar venta con stock suficiente.
  - Datos: producto P con stock 10, venta de 3 unidades.
  - Resultado esperado: venta registrada, stock queda en 7.
- CP2: Intentar venta cuando no hay stock suficiente.
  - Datos: producto P con stock 2, venta de 5 unidades.
  - Resultado esperado: sistema muestra error y no registra la venta.

Este grado de detalle demuestra en el informe que se ha pensado en escenarios válidos y de error.[^3][^8]

### 6.4 Pruebas de aceptación con usuario

En proyectos reales, se realizan pruebas de aceptación con usuarios finales (dueño de la ferretería, personal) para verificar que el sistema cubre sus necesidades. Para un trabajo académico, se puede simular este proceso usando un conjunto de escenarios representativos y evaluando el sistema con base en los objetivos iniciales.[^4][^2]

Registrar los resultados (por ejemplo, capturas de pantalla de flujos clave funcionando) complementa la evidencia de que la implementación es correcta.[^2]

***

## 7. Entregables recomendados para tu trabajo

Para cumplir las expectativas de un docente que pide análisis, diseño, implementación y pruebas, es útil organizar los entregables así:[^8][^5]

- Documento de análisis: descripción del problema, objetivos, alcance, actores, requisitos funcionales y no funcionales, diagrama de contexto y diagrama de casos de uso.
- Documento de diseño: arquitectura propuesta, diagramas de clases, diseño de base de datos (modelo entidad–relación y modelo lógico), diagramas de secuencia para casos clave, bocetos de interfaces.
- Evidencias de implementación: descripción de tecnologías usadas, estructura de carpetas del proyecto, capturas de pantalla de vistas de administrador y usuario, fragmentos de código relevantes.
- Documento o sección de pruebas: plan de pruebas, lista de casos de prueba, resultados (éxito/fallo) y evidencias.

Esta estructura está alineada con prácticas comunes para documentar proyectos de sistemas de inventario web y con los marcos del SDLC.[^3][^8][^2]

***

## 8. Conclusiones

El desarrollo de una aplicación web para ferretería se adapta muy bien a la estructura de análisis, diseño, implementación y pruebas, lo que facilita documentar el proyecto de forma académica. Iniciar con requisitos claros y un buen diseño de base de datos reduce problemas en etapas posteriores, en especial en el manejo de inventario y reportes.[^12][^8][^3][^2]

La diferenciación entre vista administrador y vista usuario refuerza la importancia de la gestión de roles, la seguridad y la usabilidad en la arquitectura propuesta. Siguiendo las recomendaciones de esta guía, es posible presentar un trabajo sólido que evidencie dominio de las fases del SDLC aplicado a un caso concreto de ferretería.[^2][^7]

---

## References

1. [SDLC comprises seven different stages: planning, analysis, design ...](https://www.slideshare.net/slideshow/sdlc-comprises-seven-different-stages-planning-analysis-design-development-testing-implementation-and-maintenance-all-are-necessary-for-delivering-a-high-quality-and-cost-effective-product-in-the-shortest-time-frame-possible/270872687) - SDLC comprises seven different stages: planning, analysis, design, development, testing, implementat...

2. [[PDF] Design and Implementation of a Web-Based Inventory Control ...](https://journals.nipes.org/index.php/njstr/article/download/255/269/315) - The web-based Inventory Control system was developed using the Waterfall Software development approa...

3. [7 Phases of SDLC: Software Development Life Cycle Guide](https://contextqa.com/blog/the-7-phases-of-software-development-life-cycle/) - What are the 7 phases of SDLC? Planning, Requirement Analysis, Design, Implementation (Coding), Test...

4. [Case Study: Transforming Inventory Management—How Mobile ...](https://www.linkedin.com/pulse/case-study-transforming-inventory-managementhow-mobile-yisoc) - The web-based system provides real-time visibility of inventory, allowing the customer to track mate...

5. [Software Development Life Cycle (SDLC) - GeeksforGeeks](https://www.geeksforgeeks.org/software-engineering/software-development-life-cycle-sdlc/) - The Software Development Life Cycle (SDLC) is a structured process used to plan, design, develop, te...

6. [Inventory management web application to improve operational ...](https://www.tmasolutions.com/case-studies/inventory-management-web-application-to-improve-operational-efficiency-and-client-satisfaction) - Case Study: Inventory management web application to improve operational efficiency and client satisf...

7. [UX Case-Study on ‘Optistock’ an inventory management application](https://medium.com/@adzokositsofe/ux-case-study-on-optistock-an-inventory-management-application-9d8842395db8) - Simplifying Inventory and empowering businesses

8. [SDLC: Design, Implementation, Testing | PDF - Scribd](https://www.scribd.com/document/209814080/Overview-on-Testing) - The key phases of the SDLC model include system/information engineering and modeling, software requi...

9. [Software Development Life Cycle | Microsoft Power Automate](https://www.microsoft.com/en-in/power-platform/topics/phases-of-the-software-development-lifecycle) - Phases of the software development life cycle include planning, analysis, design, development, testi...

10. [Sistema de-control-de-ferreteria | PDF - Slideshare](https://es.slideshare.net/slideshow/sistema-decontroldeferreteria/62395174) - El documento describe los requerimientos funcionales y técnicos para un sistema de control de ferret...

11. [¿Qué es la gestión de requisitos? - IBM](https://www.ibm.com/mx-es/think/topics/what-is-requirements-management) - Los requisitos funcionales se refieren a la funcionalidad de un nuevo sistema, producto o aplicación...

12. [Requisitos funcionales y no funcionales (con ejemplos)](https://visuresolutions.com/es/gu%C3%ADa-de-limosna/requisitos-funcionales-vs-no-funcionales/) - Los requisitos funcionales describen lo que debe hacer un sistema, centrándose en acciones, comporta...

13. [Requerimientos Funcionales y No Funcionales | PDF | Software](https://es.scribd.com/document/627637492/REQUERIMIENTOS-FUNCIONALES-Y-NO-FUNCIONALES) - El documento especifica los requisitos funcionales y no funcionales para un sistema de software para...

14. [Case study for Inventory Management System Software - Slideshare](https://www.slideshare.net/slideshow/case-study-for-inventory-management-system-software/34840988) - The document presents a case study for Brainvire Infotech's centralized inventory system, designed f...

