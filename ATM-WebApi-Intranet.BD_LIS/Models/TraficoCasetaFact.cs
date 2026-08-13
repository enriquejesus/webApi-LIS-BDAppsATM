using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetaFact
{
    public int IdCasetafact { get; set; }

    public int? IdArea { get; set; }

    public int? IdProveedor { get; set; }

    public decimal Monto { get; set; }

    public decimal Iva { get; set; }

    public string StatusFact { get; set; } = null!;

    public string NumFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public decimal MontoSinconciliar { get; set; }

    public decimal MontoReconocido { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? ArchivoIave { get; set; }

    public string? Justificacion { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual ICollection<TraficoCasetaviaje> TraficoCasetaviajes { get; set; } = new List<TraficoCasetaviaje>();
}
