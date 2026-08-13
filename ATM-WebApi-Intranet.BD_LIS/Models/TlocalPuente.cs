using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalPuente
{
    public int IdPuente { get; set; }

    public string Nombre { get; set; } = null!;

    public int CptoCobroCteUsa { get; set; }

    public int ConceptoPagoOpUsa { get; set; }

    public decimal PrecioHrRojomex { get; set; }

    public decimal PagoOpHrRojomex { get; set; }

    public decimal PrecioHrRojousa { get; set; }

    public string? HrPagaRojo { get; set; }

    public decimal PagoOpHrRojousa { get; set; }

    public int? CptoCobroCteMex { get; set; }

    public int ConceptoPagoOpMex { get; set; }

    public decimal CostoPuente { get; set; }

    public decimal IvaPuente { get; set; }

    public int IdArea { get; set; }

    public virtual TraficoConcepto ConceptoPagoOpMexNavigation { get; set; } = null!;

    public virtual TraficoConcepto ConceptoPagoOpUsaNavigation { get; set; } = null!;

    public virtual TraficoFactOtro? CptoCobroCteMexNavigation { get; set; }

    public virtual TraficoFactOtro CptoCobroCteUsaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ICollection<TlocalDistancia> TlocalDistancia { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalPuentesPuntosintere> TlocalPuentesPuntosinteres { get; set; } = new List<TlocalPuentesPuntosintere>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdPuenteNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdPuenteSolNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalles { get; set; } = new List<TlocalTarifaDetalle>();
}
