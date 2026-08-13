-- =====================================================================
-- Sistema de E-commerce - Ecommerce
-- Script de creación de base de datos, tablas y datos semilla
-- =====================================================================

IF DB_ID('Ecommerce') IS NULL
BEGIN
    CREATE DATABASE Ecommerce;
END
GO

USE Ecommerce;
GO

CREATE TABLE Categoria(
 CategoriaId INT IDENTITY(1,1) NOT NULL,
 Nombre NVARCHAR(100) NOT NULL,
 Descripcion NVARCHAR(500) NULL,
 Activo BIT NOT NULL DEFAULT(1),
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Categoria
 PRIMARY KEY(CategoriaId),
 CONSTRAINT UQ_Categoria_Nombre
 UNIQUE(Nombre)
);
GO

CREATE TABLE Producto(
 ProductoId INT IDENTITY(1,1) NOT NULL,
 CategoriaId INT NOT NULL,
 Nombre NVARCHAR(150) NOT NULL,
 Descripcion NVARCHAR(1000) NULL,
 Sku NVARCHAR(50) NOT NULL,
 Precio DECIMAL(18,2) NOT NULL,
 Stock INT NOT NULL,
 ImagenUrl NVARCHAR(500) NULL,
 Color NVARCHAR(30) NULL,
 Activo BIT NOT NULL DEFAULT(1),
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Producto
 PRIMARY KEY(ProductoId),
 CONSTRAINT UQ_Producto_Sku
 UNIQUE(Sku),
 CONSTRAINT FK_Producto_Categoria
 FOREIGN KEY(CategoriaId)
 REFERENCES Categoria(CategoriaId),
 CONSTRAINT CK_Producto_Precio
 CHECK(Precio >= 0),
 CONSTRAINT CK_Producto_Stock
 CHECK(Stock >= 0)
);
GO

CREATE TABLE Cliente(
 ClienteId INT IDENTITY(1,1) NOT NULL,
 Nombre NVARCHAR(100) NOT NULL,
 Apellidos NVARCHAR(150) NOT NULL,
 Correo NVARCHAR(254) NOT NULL,
 Telefono NVARCHAR(25) NULL,
 Activo BIT NOT NULL DEFAULT(1),
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Cliente
 PRIMARY KEY(ClienteId),
 CONSTRAINT UQ_Cliente_Correo
 UNIQUE(Correo)
);
GO

CREATE TABLE Usuario(
 UsuarioId INT IDENTITY(1,1) NOT NULL,
 Correo NVARCHAR(254) NOT NULL,
 PasswordHash NVARCHAR(200) NOT NULL,
 Rol NVARCHAR(20) NOT NULL,
 ClienteId INT NULL,
 Activo BIT NOT NULL DEFAULT(1),
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Usuario
 PRIMARY KEY(UsuarioId),
 CONSTRAINT UQ_Usuario_Correo
 UNIQUE(Correo),
 CONSTRAINT FK_Usuario_Cliente
 FOREIGN KEY(ClienteId)
 REFERENCES Cliente(ClienteId)
);
GO

CREATE TABLE Direccion(
 DireccionId INT IDENTITY(1,1) NOT NULL,
 ClienteId INT NOT NULL,
 Etiqueta NVARCHAR(50) NOT NULL,
 Linea1 NVARCHAR(200) NOT NULL,
 Linea2 NVARCHAR(200) NULL,
 Ciudad NVARCHAR(100) NOT NULL,
 Provincia NVARCHAR(100) NOT NULL,
 CodigoPostal NVARCHAR(20) NOT NULL,
 Pais NVARCHAR(100) NOT NULL,
 EsPredeterminada BIT NOT NULL DEFAULT(0),
 Activo BIT NOT NULL DEFAULT(1),
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Direccion
 PRIMARY KEY(DireccionId),
 CONSTRAINT FK_Direccion_Cliente
 FOREIGN KEY(ClienteId)
 REFERENCES Cliente(ClienteId)
);
GO

CREATE TABLE Carrito(
 CarritoId INT IDENTITY(1,1) NOT NULL,
 ClienteId INT NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Carrito
 PRIMARY KEY(CarritoId),
 CONSTRAINT UQ_Carrito_Cliente
 UNIQUE(ClienteId),
 CONSTRAINT FK_Carrito_Cliente
 FOREIGN KEY(ClienteId)
 REFERENCES Cliente(ClienteId)
);
GO

CREATE TABLE CarritoItem(
 CarritoItemId INT IDENTITY(1,1) NOT NULL,
 CarritoId INT NOT NULL,
 ProductoId INT NOT NULL,
 Cantidad INT NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_CarritoItem
 PRIMARY KEY(CarritoItemId),
 CONSTRAINT UQ_CarritoItem
 UNIQUE(CarritoId, ProductoId),
 CONSTRAINT FK_CarritoItem_Carrito
 FOREIGN KEY(CarritoId)
 REFERENCES Carrito(CarritoId),
 CONSTRAINT FK_CarritoItem_Producto
 FOREIGN KEY(ProductoId)
 REFERENCES Producto(ProductoId),
 CONSTRAINT CK_CarritoItem_Cantidad
 CHECK(Cantidad > 0)
);
GO

CREATE TABLE Pedido(
 PedidoId INT IDENTITY(1,1) NOT NULL,
 ClienteId INT NOT NULL,
 DireccionId INT NOT NULL,
 FechaPedido DATETIME2(3) NOT NULL,
 Estado NVARCHAR(20) NOT NULL,
 Subtotal DECIMAL(18,2) NOT NULL,
 Impuesto DECIMAL(18,2) NOT NULL,
 Total DECIMAL(18,2) NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Pedido
 PRIMARY KEY(PedidoId),
 CONSTRAINT FK_Pedido_Cliente
 FOREIGN KEY(ClienteId)
 REFERENCES Cliente(ClienteId),
 CONSTRAINT FK_Pedido_Direccion
 FOREIGN KEY(DireccionId)
 REFERENCES Direccion(DireccionId),
 CONSTRAINT CK_Pedido_Total
 CHECK(Total >= 0)
);
GO

CREATE TABLE DetallePedido(
 DetallePedidoId INT IDENTITY(1,1) NOT NULL,
 PedidoId INT NOT NULL,
 ProductoId INT NOT NULL,
 Cantidad INT NOT NULL,
 PrecioUnitario DECIMAL(18,2) NOT NULL,
 Subtotal DECIMAL(18,2) NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_DetallePedido
 PRIMARY KEY(DetallePedidoId),
 CONSTRAINT FK_DetallePedido_Pedido
 FOREIGN KEY(PedidoId)
 REFERENCES Pedido(PedidoId),
 CONSTRAINT FK_DetallePedido_Producto
 FOREIGN KEY(ProductoId)
 REFERENCES Producto(ProductoId),
 CONSTRAINT CK_DetallePedido_Cantidad
 CHECK(Cantidad > 0)
);
GO

CREATE TABLE Pago(
 PagoId INT IDENTITY(1,1) NOT NULL,
 PedidoId INT NOT NULL,
 MetodoPago NVARCHAR(50) NOT NULL,
 MontoPagado DECIMAL(18,2) NOT NULL,
 Estado NVARCHAR(20) NOT NULL,
 ReferenciaTransaccion NVARCHAR(100) NOT NULL,
 FechaPago DATETIME2(3) NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Pago
 PRIMARY KEY(PagoId),
 CONSTRAINT FK_Pago_Pedido
 FOREIGN KEY(PedidoId)
 REFERENCES Pedido(PedidoId),
 CONSTRAINT CK_Pago_Monto
 CHECK(MontoPagado >= 0)
);
GO

CREATE TABLE Factura(
 FacturaId INT IDENTITY(1,1) NOT NULL,
 PedidoId INT NOT NULL,
 FechaFactura DATETIME2(3) NOT NULL,
 MontoTotal DECIMAL(18,2) NOT NULL,
 CreadoEn DATETIME2(3) NOT NULL DEFAULT(sysutcdatetime()),
 CreadoPor NVARCHAR(50) NULL,
 ActualizadoEn DATETIME2(3) NULL,
 ActualizadoPor NVARCHAR(50) NULL,
 RowVer TIMESTAMP NOT NULL,
 CONSTRAINT PK_Factura
 PRIMARY KEY(FacturaId),
 CONSTRAINT UQ_Factura_Pedido
 UNIQUE(PedidoId),
 CONSTRAINT FK_Factura_Pedido
 FOREIGN KEY(PedidoId)
 REFERENCES Pedido(PedidoId),
 CONSTRAINT CK_Factura_Monto
 CHECK(MontoTotal >= 0)
);
GO

-- =====================================================================
-- Datos semilla
-- =====================================================================

-- Usuario administrador. Correo: admin@ecommerce.com / Password: Admin123!
-- El hash está en el mismo formato que genera SistemaParqueos.Utilitarios.Seguridad.PasswordHasher
-- (PBKDF2-HMACSHA256, 100000 iteraciones): "iteraciones.saltBase64.hashBase64".
INSERT INTO Usuario (Correo, PasswordHash, Rol, ClienteId, Activo)
VALUES ('admin@ecommerce.com', '100000.x64oNcGvVFOM2eLTQsCXTg==.AXUURLcY08c6Y84T6HAoMFg8/Q+sN6iBWQCtD3frUws=', 'Admin', NULL, 1);
GO

INSERT INTO Categoria (Nombre, Descripcion) VALUES
 ('Electrónica', 'Dispositivos y accesorios electrónicos'),
 ('Ropa', 'Prendas de vestir para todas las edades'),
 ('Hogar', 'Artículos para el hogar y decoración'),
 ('Deportes', 'Equipo y accesorios deportivos');
GO

INSERT INTO Producto (CategoriaId, Nombre, Descripcion, Sku, Precio, Stock) VALUES
 (1, 'Audífonos Inalámbricos', 'Audífonos bluetooth con cancelación de ruido', 'ELEC-001', 49.99, 50),
 (1, 'Cargador USB-C 65W', 'Cargador rápido compatible con laptops y celulares', 'ELEC-002', 24.99, 80),
 (1, 'Mouse Inalámbrico', 'Mouse ergonómico con receptor USB', 'ELEC-003', 15.99, 100),
 (2, 'Camiseta Básica', 'Camiseta de algodón 100%, varios colores', 'ROPA-001', 12.99, 200),
 (2, 'Chaqueta Impermeable', 'Chaqueta ligera resistente al agua', 'ROPA-002', 39.99, 60),
 (3, 'Set de Sábanas', 'Juego de sábanas matrimoniales', 'HOGAR-001', 29.99, 40),
 (3, 'Lámpara de Escritorio LED', 'Lámpara regulable con puerto USB', 'HOGAR-002', 18.99, 70),
 (4, 'Balón de Fútbol', 'Balón oficial talla 5', 'DEP-001', 22.99, 90),
 (4, 'Botella Deportiva 1L', 'Botella térmica para agua', 'DEP-002', 9.99, 150);
GO
