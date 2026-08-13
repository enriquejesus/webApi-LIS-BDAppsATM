using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoDetalleOrden
{
    public int IdDetalleOrden { get; set; }

    public int IdOrden { get; set; }

    public int IdArea { get; set; }

    public string IdComponente { get; set; } = null!;

    public int IdAccion { get; set; }

    public decimal? CostoManoObra { get; set; }

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoMoExt { get; set; }

    public decimal? CostoInsumosExt { get; set; }

    public decimal? Duracion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public decimal? DuracionFactura { get; set; }

    public int? Personas { get; set; }

    public string? TipoReparacion { get; set; }

    public int? Pendiente { get; set; }

    public int? NoVeces { get; set; }

    public decimal? DuraciónPlaneada { get; set; }

    public string? IdCodigoFalla { get; set; }

    public string? ComponenteReclamado { get; set; }

    public string? ObservacionesGarantia { get; set; }

    public bool GarantiaComponente { get; set; }

    public int? DiasUltimoTrabajo { get; set; }

    public decimal? PorcIvaOste { get; set; }

    public decimal? PrecioManoObra { get; set; }

    public decimal? PrecioInsumos { get; set; }

    public decimal? PrecioTallerExterno { get; set; }

    public int IdPosPieza { get; set; }

    public virtual MttoAccione IdAccionNavigation { get; set; } = null!;

    public virtual MttoCodigosFalla? IdCodigoFallaNavigation { get; set; }

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual MttoPosicionPiezasUnidad IdPosPiezaNavigation { get; set; } = null!;

    public virtual MttoOrden MttoOrden { get; set; } = null!;

    public virtual ICollection<MttoTiempoActividade> MttoTiempoActividades { get; set; } = new List<MttoTiempoActividade>();
}
