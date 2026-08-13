using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSalidasDir
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int EdoDoc { get; set; }

    public int EdoFactura { get; set; }

    public int? IdRecibio { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdOrden { get; set; }

    public int IdAreaDestino { get; set; }

    public int IdDeptoDestino { get; set; }

    public int? IdEntrego { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? IdAlmacenOrden { get; set; }

    public int? IdValeRecep { get; set; }

    public int? IdSolicito { get; set; }

    public int? TipoOrigen { get; set; }

    public DateTime Fecha { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public string? IdUnidad { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumEntrego { get; set; }

    public string? NomEntrego { get; set; }

    public string? NumRecibio { get; set; }

    public string? NomRecibio { get; set; }

    public string? DocOrigen { get; set; }

    public string? NoPoliza { get; set; }

    public string? CuentaConsumo { get; set; }

    public string IdTipo { get; set; } = null!;

    public string Stock { get; set; } = null!;

    public string TipoMtto { get; set; } = null!;

    public DateTime? FechaContabilizado { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? IdCanastilla { get; set; }

    public int? IdSolicitud { get; set; }

    public string Placas { get; set; } = null!;

    public int? IdBasectrocosto { get; set; }

    public int? KmsAcumulados { get; set; }

    public int IdTipoSalida { get; set; }

    public int IdKit { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaOrden { get; set; }

    public int? IdMultiEmpresaDestino { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual InventarioAlmacenKitsInsumo IdKitNavigation { get; set; } = null!;

    public virtual InventarioAlmacenTipoSalidum IdTipoSalidaNavigation { get; set; } = null!;

    public virtual ICollection<InventarioRecepcionDetConciliacion> InventarioRecepcionDetConciliacions { get; set; } = new List<InventarioRecepcionDetConciliacion>();
}
