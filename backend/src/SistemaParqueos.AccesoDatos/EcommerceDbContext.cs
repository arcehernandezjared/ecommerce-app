using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos;

public class EcommerceDbContext : DbContext
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<CarritoItem> CarritoItems => Set<CarritoItem>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("Categoria");
            e.HasKey(x => x.CategoriaId);
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique().HasDatabaseName("UQ_Categoria_Nombre");
            e.Property(x => x.Descripcion).HasMaxLength(500);
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();
        });

        modelBuilder.Entity<Producto>(e =>
        {
            e.ToTable("Producto", t =>
            {
                t.HasCheckConstraint("CK_Producto_Precio", "Precio >= 0");
                t.HasCheckConstraint("CK_Producto_Stock", "Stock >= 0");
            });
            e.HasKey(x => x.ProductoId);
            e.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.Property(x => x.Sku).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Sku).IsUnique().HasDatabaseName("UQ_Producto_Sku");
            e.Property(x => x.Precio).HasColumnType("decimal(18,2)");
            e.Property(x => x.ImagenUrl).HasMaxLength(500);
            e.Property(x => x.Color).HasMaxLength(30);
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Categoria).WithMany(c => c.Productos)
                .HasForeignKey(x => x.CategoriaId).HasConstraintName("FK_Producto_Categoria");
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Cliente");
            e.HasKey(x => x.ClienteId);
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Apellidos).HasMaxLength(150).IsRequired();
            e.Property(x => x.Correo).HasMaxLength(254).IsRequired();
            e.HasIndex(x => x.Correo).IsUnique().HasDatabaseName("UQ_Cliente_Correo");
            e.Property(x => x.Telefono).HasMaxLength(25);
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuario");
            e.HasKey(x => x.UsuarioId);
            e.Property(x => x.Correo).HasMaxLength(254).IsRequired();
            e.HasIndex(x => x.Correo).IsUnique().HasDatabaseName("UQ_Usuario_Correo");
            e.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(x => x.Rol).HasMaxLength(20).IsRequired();
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Cliente).WithOne(c => c.Usuario)
                .HasForeignKey<Usuario>(x => x.ClienteId).HasConstraintName("FK_Usuario_Cliente");
        });

        modelBuilder.Entity<Direccion>(e =>
        {
            e.ToTable("Direccion");
            e.HasKey(x => x.DireccionId);
            e.Property(x => x.Etiqueta).HasMaxLength(50).IsRequired();
            e.Property(x => x.Linea1).HasMaxLength(200).IsRequired();
            e.Property(x => x.Linea2).HasMaxLength(200);
            e.Property(x => x.Ciudad).HasMaxLength(100).IsRequired();
            e.Property(x => x.Provincia).HasMaxLength(100).IsRequired();
            e.Property(x => x.CodigoPostal).HasMaxLength(20).IsRequired();
            e.Property(x => x.Pais).HasMaxLength(100).IsRequired();
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Cliente).WithMany(c => c.Direcciones)
                .HasForeignKey(x => x.ClienteId).HasConstraintName("FK_Direccion_Cliente");
        });

        modelBuilder.Entity<Carrito>(e =>
        {
            e.ToTable("Carrito");
            e.HasKey(x => x.CarritoId);
            e.HasIndex(x => x.ClienteId).IsUnique().HasDatabaseName("UQ_Carrito_Cliente");
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Cliente).WithOne(c => c.Carrito)
                .HasForeignKey<Carrito>(x => x.ClienteId).HasConstraintName("FK_Carrito_Cliente");
        });

        modelBuilder.Entity<CarritoItem>(e =>
        {
            e.ToTable("CarritoItem", t => t.HasCheckConstraint("CK_CarritoItem_Cantidad", "Cantidad > 0"));
            e.HasKey(x => x.CarritoItemId);
            e.HasIndex(x => new { x.CarritoId, x.ProductoId }).IsUnique().HasDatabaseName("UQ_CarritoItem");
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Carrito).WithMany(c => c.Items)
                .HasForeignKey(x => x.CarritoId).HasConstraintName("FK_CarritoItem_Carrito");
            e.HasOne(x => x.Producto).WithMany(p => p.CarritoItems)
                .HasForeignKey(x => x.ProductoId).HasConstraintName("FK_CarritoItem_Producto");
        });

        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("Pedido", t => t.HasCheckConstraint("CK_Pedido_Total", "Total >= 0"));
            e.HasKey(x => x.PedidoId);
            e.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            e.Property(x => x.Subtotal).HasColumnType("decimal(18,2)");
            e.Property(x => x.Impuesto).HasColumnType("decimal(18,2)");
            e.Property(x => x.Total).HasColumnType("decimal(18,2)");
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Cliente).WithMany(c => c.Pedidos)
                .HasForeignKey(x => x.ClienteId).HasConstraintName("FK_Pedido_Cliente");
            e.HasOne(x => x.Direccion).WithMany(d => d.Pedidos)
                .HasForeignKey(x => x.DireccionId).HasConstraintName("FK_Pedido_Direccion");
        });

        modelBuilder.Entity<DetallePedido>(e =>
        {
            e.ToTable("DetallePedido", t => t.HasCheckConstraint("CK_DetallePedido_Cantidad", "Cantidad > 0"));
            e.HasKey(x => x.DetallePedidoId);
            e.Property(x => x.PrecioUnitario).HasColumnType("decimal(18,2)");
            e.Property(x => x.Subtotal).HasColumnType("decimal(18,2)");
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Pedido).WithMany(p => p.Detalles)
                .HasForeignKey(x => x.PedidoId).HasConstraintName("FK_DetallePedido_Pedido");
            e.HasOne(x => x.Producto).WithMany(p => p.DetallesPedido)
                .HasForeignKey(x => x.ProductoId).HasConstraintName("FK_DetallePedido_Producto");
        });

        modelBuilder.Entity<Pago>(e =>
        {
            e.ToTable("Pago", t => t.HasCheckConstraint("CK_Pago_Monto", "MontoPagado >= 0"));
            e.HasKey(x => x.PagoId);
            e.Property(x => x.MetodoPago).HasMaxLength(50).IsRequired();
            e.Property(x => x.MontoPagado).HasColumnType("decimal(18,2)");
            e.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            e.Property(x => x.ReferenciaTransaccion).HasMaxLength(100).IsRequired();
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Pedido).WithMany(p => p.Pagos)
                .HasForeignKey(x => x.PedidoId).HasConstraintName("FK_Pago_Pedido");
        });

        modelBuilder.Entity<Factura>(e =>
        {
            e.ToTable("Factura", t => t.HasCheckConstraint("CK_Factura_Monto", "MontoTotal >= 0"));
            e.HasKey(x => x.FacturaId);
            e.Property(x => x.MontoTotal).HasColumnType("decimal(18,2)");
            e.Property(x => x.CreadoEn).HasDefaultValueSql("sysutcdatetime()");
            e.Property(x => x.CreadoPor).HasMaxLength(50);
            e.Property(x => x.ActualizadoPor).HasMaxLength(50);
            e.Property(x => x.RowVer).IsRowVersion();

            e.HasOne(x => x.Pedido).WithOne(p => p.Factura)
                .HasForeignKey<Factura>(x => x.PedidoId).HasConstraintName("FK_Factura_Pedido");
        });

        // SQL Server (datetime2) no guarda el "Kind" de un DateTime: al releer una fila,
        // EF Core devuelve Kind=Unspecified aunque el valor almacenado sea UTC. Sin esto,
        // System.Text.Json serializa la fecha sin sufijo "Z" y el navegador la interpreta
        // como hora local en vez de UTC, corriendo la hora mostrada.
        var conversorUtc = new ValueConverter<DateTime, DateTime>(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        var conversorUtcNulable = new ValueConverter<DateTime?, DateTime?>(
            v => v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        foreach (var entidad in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propiedad in entidad.GetProperties())
            {
                if (propiedad.ClrType == typeof(DateTime))
                    propiedad.SetValueConverter(conversorUtc);
                else if (propiedad.ClrType == typeof(DateTime?))
                    propiedad.SetValueConverter(conversorUtcNulable);
            }
        }
    }
}
