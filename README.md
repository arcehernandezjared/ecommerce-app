# Mi Tienda - Sistema de E-commerce

Backend en .NET 8 (arquitectura por capas + EF Core + SQL Server) y frontend en Angular 21 (CoreUI).

Incluye panel de administración (categorías, productos, clientes, pedidos) y tienda pública
(catálogo, carrito, checkout, pago simulado, historial de pedidos) con autenticación JWT.

## Estructura

```
Entrega-SistemaParqueos/
├── backend/
│   ├── SistemaParqueos.slnx
│   ├── src/                  (5 proyectos: Dominio, Utilitarios, AccesoDatos, LogicaNegocio, API)
│   └── database/
│       └── Ecommerce.sql     (script de creación de la base de datos + datos de ejemplo)
└── frontend/                 (proyecto Angular)
```

No se incluyen `bin/`, `obj/`, `node_modules/`, `.angular/` ni `dist/` — se regeneran automáticamente
en los pasos de abajo.

## ⚠️ Antes de empezar

**Extrae este ZIP en una ruta que NO tenga el carácter `#`** (ej. evita `C:\Examen_G#\...`).
Angular usa una herramienta (Vite) que falla si la ruta del proyecto contiene ese carácter.

## Requisitos

- .NET 8 SDK
- Node.js 20+ y npm
- SQL Server (Express, Developer o similar) accesible localmente

## 1. Crear la base de datos

Ejecuta `backend/database/Ecommerce.sql` contra tu instancia de SQL Server (con SQL Server Management
Studio, Azure Data Studio, o `sqlcmd`). El script crea la base `Ecommerce` (si no existe), las tablas,
un usuario administrador y algunas categorías/productos de ejemplo.

```
sqlcmd -S "TU_SERVIDOR\TU_INSTANCIA" -U sa -P TU_PASSWORD -i backend\database\Ecommerce.sql
```

**Credenciales del administrador sembrado:**
- Correo: `admin@ecommerce.com`
- Contraseña: `Admin123!`

## 2. Configurar la conexión

Abre `backend/src/SistemaParqueos.API/appsettings.json` y ajusta `ConnectionStrings:EcommerceDB`
con los datos de **tu** servidor (nombre del servidor, usuario y contraseña). Por defecto está
configurado con autenticación SQL (`User ID=sa`) — cámbialo si tu servidor usa autenticación de
Windows o credenciales distintas.

También puedes cambiar la clave secreta de JWT (`Jwt:Key`) por una propia; con la de ejemplo funciona
igual para un entorno local/académico.

## 3. Levantar el backend

```
cd backend/src/SistemaParqueos.API
dotnet restore
dotnet run
```

Queda escuchando en `http://localhost:5178` (Swagger en `http://localhost:5178/swagger`).

## 4. Levantar el frontend

```
cd frontend
npm install --legacy-peer-deps
npm start
```

> El `--legacy-peer-deps` es necesario: el `package-lock.json` original del proyecto (generado
> por el template de CoreUI) trae una combinación de versiones de Angular con un conflicto de
> peer dependencies. Con esa bandera instala sin problema; sin ella, `npm install` falla.

Se abre en `http://localhost:4200`.

Si cambias el puerto del backend, actualiza `frontend/src/environments/environment.development.ts`
(campo `baseUrl`) para que apunte al puerto correcto.

## Flujo de uso

- **Tienda pública** (`/tienda`): catálogo de productos abierto a cualquier visitante. Para agregar
  al carrito, pagar o ver pedidos hace falta iniciar sesión como cliente (`/login`, `/registro`).
- **Panel admin** (`/admin`): requiere iniciar sesión con el usuario administrador sembrado.
  Permite gestionar categorías, productos, clientes y el estado de los pedidos.
- El pago (`/tienda/pago/:pedidoId`) es **simulado**: no se conecta a ninguna pasarela real, siempre
  aprueba pagos sobre pedidos pendientes y genera la factura correspondiente.

## Notas

- El borrado de Categorías y Productos es **físico** (elimina la fila). Si un registro tiene datos
  relacionados, el sistema responde con un mensaje claro en vez de dejarte borrarlo, para no romper
  la integridad de la base de datos.
- Los Clientes no se eliminan desde el panel admin; se desactivan con el interruptor "Activo".
- Cada cliente tiene un carrito único que se crea automáticamente al registrarse.
