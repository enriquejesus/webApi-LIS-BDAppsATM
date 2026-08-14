using System;
using System.Collections.Generic;
using ATM_WebApi_Intranet.BD_241.Models;
using Microsoft.EntityFrameworkCore;

namespace ATM_WebApi_Intranet.BD_241.Context;

public partial class Bd241Contex : DbContext
{
    public Bd241Contex()
    {
    }

    public Bd241Contex(DbContextOptions<Bd241Contex> options)
        : base(options)
    {
    }


    

    public virtual DbSet<ActivosMtto> ActivosMttos { get; set; }

    public virtual DbSet<CatComponentesInspeccion> CatComponentesInspeccions { get; set; }

    public virtual DbSet<CatTiposFalla> CatTiposFallas { get; set; }

    public virtual DbSet<ConfiguracionesMtto> ConfiguracionesMttos { get; set; }

    public virtual DbSet<InspeccionDetalleFalla> InspeccionDetalleFallas { get; set; }

    public virtual DbSet<InspeccionDetallesFalla> InspeccionDetallesFallas { get; set; }

    public virtual DbSet<InspeccionesPerimetrale> InspeccionesPerimetrales { get; set; }

    public virtual DbSet<MovimientosPatio> MovimientosPatios { get; set; }

    public virtual DbSet<MovimientosPatioDetalleEquipo> MovimientosPatioDetalleEquipos { get; set; }

    public virtual DbSet<OpcionesFalla> OpcionesFallas { get; set; }

    public virtual DbSet<OpcionesPrincipalesMtto> OpcionesPrincipalesMttos { get; set; }

    public virtual DbSet<OpcionesSecundariaMtto> OpcionesSecundariaMttos { get; set; }

    public virtual DbSet<OpcionesTerciariaMtto> OpcionesTerciariaMttos { get; set; }

    public virtual DbSet<PosicionesFalla> PosicionesFallas { get; set; }

    public virtual DbSet<RegistrosMtto> RegistrosMttos { get; set; }

    // ============================================================
    // NUEVOS DbSet PARA EL FLUJO DE TRABAJO
    // ============================================================
    public virtual DbSet<CatEstatusMovimiento> CatEstatusMovimientos { get; set; }
    public virtual DbSet<MovimientoBitacora> MovimientoBitacoras { get; set; }
    public virtual DbSet<MovimientoCostos> MovimientoCostos { get; set; }
    public virtual DbSet<MovimientoValidacionTrafico> MovimientoValidacionTraficos { get; set; }
    public virtual DbSet<MovimientoMantenimiento> MovimientoMantenimientos { get; set; }
    public virtual DbSet<MovimientoSeguro> MovimientoSeguros { get; set; }
    public virtual DbSet<MovimientoDescuento> MovimientoDescuentos { get; set; }
    public virtual DbSet<MovimientoActualizacionMonto> MovimientoActualizacionMontos { get; set; }
    public virtual DbSet<MovimientoAbono> MovimientoAbonos { get; set; }
    public virtual DbSet<SaldoGeneral> SaldoGenerals { get; set; }
    public virtual DbSet<SaldoMovimientoDetalle> SaldoMovimientoDetalles { get; set; }
    public virtual DbSet<ListadoOpcionesCargo> ListadoOpcionesCargo { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ============================================================
        // TABLAS EXISTENTES - EXCLUIDAS DE MIGRACIONES
        // ============================================================

        modelBuilder.Entity<ActivosMtto>(entity =>
        {
            entity.ToTable("ActivosMttos", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdActivo);
            entity.HasIndex(e => e.IdConfigActual, "IX_ActivosMttos_IdConfigActual");
            entity.HasOne(d => d.IdConfigActualNavigation).WithMany(p => p.ActivosMttos)
                .HasForeignKey(d => d.IdConfigActual)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<CatComponentesInspeccion>(entity =>
        {
            entity.ToTable("Cat_ComponentesInspeccion", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdComponente);
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.NombreComponente).HasMaxLength(100);
            entity.Property(e => e.TipoUnidad).HasMaxLength(20);
            entity.Property(e => e.Zona).HasMaxLength(50);
        });

        modelBuilder.Entity<CatTiposFalla>(entity =>
        {
            entity.ToTable("Cat_TiposFalla", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdFalla);
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });

        modelBuilder.Entity<ConfiguracionesMtto>(entity =>
        {
            entity.ToTable("ConfiguracionesMttos", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdConfig);
            entity.HasIndex(e => e.IdDolly, "IX_ConfiguracionesMttos_IdDolly");
            entity.HasIndex(e => e.IdTanque1, "IX_ConfiguracionesMttos_IdTanque1");
            entity.HasIndex(e => e.IdTanque2, "IX_ConfiguracionesMttos_IdTanque2");
            entity.HasIndex(e => e.IdTractor, "IX_ConfiguracionesMttos_IdTractor");
            entity.Property(e => e.TipoConfig).HasMaxLength(50);
        });

        modelBuilder.Entity<InspeccionDetalleFalla>(entity =>
        {
            // ✅ CAMBIAR: "InspeccionDetalleFalla" → "InspeccionDetalleFallas"
            entity.ToTable("InspeccionDetalleFallas", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdDetalleFalla);
            entity.HasIndex(e => e.IdComponente, "IX_InspeccionDetalleFallas_IdComponente");
            entity.HasIndex(e => e.IdFalla, "IX_InspeccionDetalleFallas_IdFalla");
            entity.HasIndex(e => e.IdMovimiento, "IX_InspeccionDetalleFallas_IdMovimiento");
            entity.Property(e => e.Comentarios).HasMaxLength(255);
            entity.Property(e => e.EconomicoUnidad).HasMaxLength(20);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdComponenteNavigation).WithMany(p => p.InspeccionDetalleFallas)
                .HasForeignKey(d => d.IdComponente)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IdFallaNavigation).WithMany(p => p.InspeccionDetalleFallas)
                .HasForeignKey(d => d.IdFalla)
                .OnDelete(DeleteBehavior.ClientSetNull);

            // ✅ Esto está bien: usa "Fallas" que es la propiedad en MovimientosPatio
            entity.HasOne(d => d.IdMovimientoNavigation)
                  .WithMany(p => p.Fallas)
                  .HasForeignKey(d => d.IdMovimiento);
        });

        modelBuilder.Entity<InspeccionDetallesFalla>(entity =>
        {
            entity.ToTable("InspeccionDetallesFallas", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdDetalleFalla);
            entity.HasIndex(e => e.IdInspeccion, "IX_InspeccionDetallesFallas_IdInspeccion");
            entity.HasOne(d => d.IdInspeccionNavigation).WithMany(p => p.InspeccionDetallesFallas).HasForeignKey(d => d.IdInspeccion);
        });

        modelBuilder.Entity<InspeccionesPerimetrale>(entity =>
        {
            entity.ToTable("InspeccionesPerimetrales", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdInspeccion);
            entity.Property(e => e.Unidad)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<MovimientosPatio>(entity =>
        {
            entity.ToTable("MovimientosPatio", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdMovimiento);
            entity.Property(e => e.Cliente).HasMaxLength(150);
            entity.Property(e => e.Configuracion).HasMaxLength(50);
            entity.Property(e => e.DescripcionEstatus).HasMaxLength(100);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NombrePersonalRegistro).HasMaxLength(100);
            entity.Property(e => e.Operador).HasMaxLength(100);
            entity.Property(e => e.Producto).HasMaxLength(100);
            entity.Property(e => e.Ruta).HasMaxLength(150);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(20);
            entity.Property(e => e.TotalCostoAcumulado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalAbonado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SaldoPendiente).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MontoAjustadoPorLiquidaciones).HasColumnType("decimal(18,2)");

            // ============================================================
            // RELACIONES DE MOVIMIENTOSPATIO CON NUEVAS TABLAS
            // ============================================================

            // Relación con CatEstatusMovimiento
            entity.HasOne(d => d.EstatusActualNavigation)
                  .WithMany(p => p.Movimientos)
                  .HasForeignKey(d => d.IdEstatusActual)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoBitacora (uno a muchos)
            entity.HasMany(d => d.Bitacora)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoCostos (uno a muchos)
            entity.HasMany(d => d.Costos)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoAbono (uno a muchos)
            entity.HasMany(d => d.Abonos)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoDescuento (uno a muchos)
            entity.HasMany(d => d.Descuentos)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoActualizacionMonto (uno a muchos)
            entity.HasMany(d => d.ActualizacionesMontos)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoValidacionTrafico (uno a uno)
            entity.HasOne(d => d.ValidacionTrafico)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey<MovimientoValidacionTrafico>(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoMantenimiento (uno a uno)
            entity.HasOne(d => d.Mantenimiento)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey<MovimientoMantenimiento>(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relación con MovimientoSeguro (uno a uno - opcional)
            entity.HasOne(d => d.Seguro)
                  .WithOne(p => p.Movimiento)
                  .HasForeignKey<MovimientoSeguro>(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientosPatioDetalleEquipo>(entity =>
        {
            // ✅ CAMBIAR: "MovimientosPatioDetalleEquipo" → "MovimientosPatioDetalleEquipos"
            entity.ToTable("MovimientosPatioDetalleEquipos", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdDetalleEquipo);
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientosPatioDetalleEquipos_IdMovimiento");
            entity.Property(e => e.IdUnidad).HasMaxLength(20);
            entity.Property(e => e.RolEquipo).HasMaxLength(30);
            entity.HasOne(d => d.IdMovimientoNavigation)
                  .WithMany(p => p.Equipos)
                  .HasForeignKey(d => d.IdMovimiento);
        });

        modelBuilder.Entity<OpcionesFalla>(entity =>
        {
            entity.ToTable("OpcionesFallas", t => t.ExcludeFromMigrations());
            entity.Property(e => e.FallaDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OpcionesPrincipalesMtto>(entity =>
        {
            entity.ToTable("OpcionesPrincipalesMtto", t => t.ExcludeFromMigrations());
            entity.Property(e => e.Opcion).IsUnicode(false);
        });

        modelBuilder.Entity<OpcionesSecundariaMtto>(entity =>
        {
            entity.ToTable("OpcionesSecundariaMtto", t => t.ExcludeFromMigrations());
            entity.Property(e => e.Descripcion).IsUnicode(false);
        });

        modelBuilder.Entity<OpcionesTerciariaMtto>(entity =>
        {
            entity.ToTable("OpcionesTerciariaMtto", t => t.ExcludeFromMigrations());
            entity.Property(e => e.Opcion).IsUnicode(false);
        });

        modelBuilder.Entity<PosicionesFalla>(entity =>
        {
            entity.ToTable("PosicionesFallas", t => t.ExcludeFromMigrations());
            entity.Property(e => e.DescFalla)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RegistrosMtto>(entity =>
        {
            entity.ToTable("RegistrosMtto", t => t.ExcludeFromMigrations());
            entity.HasKey(e => e.IdRegistro);
            entity.HasIndex(e => e.IdInspeccion, "IX_RegistrosMtto_IdInspeccion");
            entity.HasIndex(e => e.IdOpcionPrincipal, "IX_RegistrosMtto_IdOpcionPrincipal");
            entity.HasIndex(e => e.IdOpcionSecundaria, "IX_RegistrosMtto_IdOpcionSecundaria");
            entity.HasIndex(e => e.IdOpcionTerciaria, "IX_RegistrosMtto_IdOpcionTerciaria");

            entity.Property(e => e.CambioEstatus).IsUnicode(false);
            entity.Property(e => e.Comentario).IsUnicode(false);
            entity.Property(e => e.FechaAcambio)
                .HasColumnType("datetime")
                .HasColumnName("FechaACambio");
            entity.Property(e => e.FechaImg2Ingreso).HasColumnType("datetime");
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Odm).HasColumnName("ODM");
            entity.Property(e => e.OpcionElegida).IsUnicode(false);
            entity.Property(e => e.Unidad)
                .IsUnicode(false)
                .HasDefaultValue("", "DF__Registros__Unida__32E0915F");
            entity.Property(e => e.Usuario).IsUnicode(false);

            entity.HasOne(d => d.IdInspeccionNavigation).WithMany(p => p.RegistrosMttos)
                .HasForeignKey(d => d.IdInspeccion)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.IdOpcionPrincipalNavigation).WithMany(p => p.RegistrosMttos).HasForeignKey(d => d.IdOpcionPrincipal);

            entity.HasOne(d => d.IdOpcionSecundariaNavigation).WithMany(p => p.RegistrosMttos).HasForeignKey(d => d.IdOpcionSecundaria);

            entity.HasOne(d => d.IdOpcionTerciariaNavigation).WithMany(p => p.RegistrosMttos).HasForeignKey(d => d.IdOpcionTerciaria);
        });

        // ============================================================
        // NUEVAS TABLAS - SE CREARÁN CON LA MIGRACIÓN
        // ============================================================

        // 1. CatEstatusMovimiento
        modelBuilder.Entity<CatEstatusMovimiento>(entity =>
        {
            entity.HasKey(e => e.IdEstatus);
            entity.ToTable("CatEstatusMovimiento");
            entity.Property(e => e.NombreEstatus).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Etapa).HasMaxLength(30).IsRequired();
            entity.Property(e => e.ColorHex).HasMaxLength(7);
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Orden).HasDefaultValue(0);
        });

        // 2. MovimientoBitacora
        modelBuilder.Entity<MovimientoBitacora>(entity =>
        {
            entity.HasKey(e => e.IdBitacora);
            entity.ToTable("MovimientoBitacora");
            entity.Property(e => e.NombrePersonalResponsable).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.Motivo).HasMaxLength(200);
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.EstatusAnteriorNavigation)
                  .WithMany()
                  .HasForeignKey(d => d.IdEstatusAnterior)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.EstatusNuevoNavigation)
                  .WithMany()
                  .HasForeignKey(d => d.IdEstatusNuevo)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoBitacora_IdMovimiento");
            entity.HasIndex(e => e.IdEstatusAnterior, "IX_MovimientoBitacora_IdEstatusAnterior");
            entity.HasIndex(e => e.IdEstatusNuevo, "IX_MovimientoBitacora_IdEstatusNuevo");
        });

        // 3. MovimientoCostos
        modelBuilder.Entity<MovimientoCostos>(entity =>
        {
            entity.HasKey(e => e.IdCosto);
            entity.ToTable("MovimientoCostos");
            entity.Property(e => e.CostoMantenimientoPiezas).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoManoObra).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoSeguro).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoOperacional).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoOperador).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Iva).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalGeneral).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SaldoPendiente).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MontoPagado).HasColumnType("decimal(18,2)");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoCostos_IdMovimiento");
        });

        // 4. MovimientoValidacionTrafico
        modelBuilder.Entity<MovimientoValidacionTrafico>(entity =>
        {
            entity.HasKey(e => e.IdValidacion);
            entity.ToTable("MovimientoValidacionTrafico");
            entity.Property(e => e.ComentarioBreve).HasMaxLength(500);
            entity.Property(e => e.NombrePersonalTrafico).HasMaxLength(100).IsRequired();
            entity.Property(e => e.FechaValidacion).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoValidacionTrafico_IdMovimiento").IsUnique();
        });

        // 5. MovimientoMantenimiento
        modelBuilder.Entity<MovimientoMantenimiento>(entity =>
        {
            entity.HasKey(e => e.IdMantenimiento);
            entity.ToTable("MovimientoMantenimiento");
            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.NombrePersonalMantenimiento).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CostoPieza).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.FechaMantenimiento).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoMantenimiento_IdMovimiento").IsUnique();
        });

        // 6. MovimientoSeguro
        modelBuilder.Entity<MovimientoSeguro>(entity =>
        {
            entity.HasKey(e => e.IdSeguro);
            entity.ToTable("MovimientoSeguro");
            entity.Property(e => e.CostoEstimado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.NombrePersonalGerenteCalidad).HasMaxLength(100);
            entity.Property(e => e.ComentarioGerente).HasMaxLength(500);
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoSeguro_IdMovimiento").IsUnique();
        });

        // 7. MovimientoDescuento
        modelBuilder.Entity<MovimientoDescuento>(entity =>
        {
            entity.HasKey(e => e.IdDescuento);
            entity.ToTable("MovimientoDescuento");
            entity.Property(e => e.NumeroReferenciaRH).HasMaxLength(50);
            entity.Property(e => e.NombrePersonalRH).HasMaxLength(100);
            entity.Property(e => e.ComentarioRH).HasMaxLength(500);
            entity.Property(e => e.ConceptoDescuento).HasMaxLength(100);
            entity.Property(e => e.PeriodoNomina).HasMaxLength(20);
            entity.Property(e => e.NombrePersonalLiquidaciones).HasMaxLength(100);
            entity.Property(e => e.ComentarioLiquidaciones).HasMaxLength(500);
            entity.Property(e => e.Estatus).HasMaxLength(30).IsRequired();
            entity.Property(e => e.MontoDescuento).HasColumnType("decimal(18,2)");
            entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoDescuento_IdMovimiento");
            entity.HasIndex(e => e.NumeroReferenciaRH, "IX_MovimientoDescuento_NumeroReferenciaRH");
        });

        // 8. MovimientoActualizacionMonto
        modelBuilder.Entity<MovimientoActualizacionMonto>(entity =>
        {
            entity.HasKey(e => e.IdActualizacion);
            entity.ToTable("MovimientoActualizacionMonto");
            entity.Property(e => e.NombrePersonalAgente).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Concepto).HasMaxLength(100).IsRequired();
            entity.Property(e => e.MotivoActualizacion).HasMaxLength(500);
            entity.Property(e => e.MontoAnterior).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MontoNuevo).HasColumnType("decimal(18,2)");
            entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoActualizacionMonto_IdMovimiento");
            entity.HasIndex(e => e.IdDescuento, "IX_MovimientoActualizacionMonto_IdDescuento");
            entity.HasOne(d => d.Descuento)
                  .WithMany()
                  .HasForeignKey(d => d.IdDescuento)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // 9. MovimientoAbono
        modelBuilder.Entity<MovimientoAbono>(entity =>
        {
            entity.HasKey(e => e.IdAbono);
            entity.ToTable("MovimientoAbono");
            entity.Property(e => e.MontoAbonado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Concepto).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Referencia).HasMaxLength(50);
            entity.Property(e => e.NombrePersonalRegistro).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.FechaAbono).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdMovimiento, "IX_MovimientoAbono_IdMovimiento");
            entity.HasIndex(e => e.IdCosto, "IX_MovimientoAbono_IdCosto");
            entity.HasOne(d => d.Costo)
                  .WithMany(p => p.Abonos)
                  .HasForeignKey(d => d.IdCosto)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.Movimiento)
                  .WithMany(p => p.Abonos)
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict); // ✅ Cambiado a Restrict
        });

        // 10. SaldoGeneral
        modelBuilder.Entity<SaldoGeneral>(entity =>
        {
            entity.HasKey(e => e.IdSaldo);
            entity.ToTable("SaldoGeneral");
            entity.Property(e => e.IdOperador).HasMaxLength(100);
            entity.Property(e => e.IdUnidad).HasMaxLength(20);
            entity.Property(e => e.SaldoActual).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SaldoPorCobrar).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SaldoPagado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.UltimoMovimientoReferencia).HasMaxLength(50);
            entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdOperador, "IX_SaldoGeneral_IdOperador");
            entity.HasIndex(e => e.IdUnidad, "IX_SaldoGeneral_IdUnidad");
        });

        // 11. SaldoMovimientoDetalle
        modelBuilder.Entity<SaldoMovimientoDetalle>(entity =>
        {
            entity.HasKey(e => e.IdDetalle);
            entity.ToTable("SaldoMovimientoDetalle");
            entity.Property(e => e.MontoAfectado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TipoAfectacion).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Concepto).HasMaxLength(200);
            entity.Property(e => e.FechaAfectacion).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.IdSaldo, "IX_SaldoMovimientoDetalle_IdSaldo");
            entity.HasIndex(e => e.IdMovimiento, "IX_SaldoMovimientoDetalle_IdMovimiento");
            entity.HasOne(d => d.Saldo)
                  .WithMany(p => p.Detalles)
                  .HasForeignKey(d => d.IdSaldo)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Movimiento)
                  .WithMany()
                  .HasForeignKey(d => d.IdMovimiento)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ListadoOpcionesCargo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DescripcionOpcion)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("descripcion_opcion");

            entity.Property(e => e.FechaCreacion)
                .HasColumnName("fecha_creacion")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.FechaActualizacion)
                .HasColumnName("fecha_actualizacion");

            entity.Property(e => e.Activo)
                .HasColumnName("activo")
                .HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}