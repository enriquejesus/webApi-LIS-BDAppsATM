using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioBienesSerD
{
    public int IdArea { get; set; }

    public int IdVale { get; set; }

    public string IdActividad { get; set; } = null!;

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoManoObra { get; set; }

    public int? GarKms { get; set; }

    public int? GarDias { get; set; }

    public string? EspecificacionDet { get; set; }

    public decimal CostoInsumosBruto { get; set; }

    public decimal CostoManoObraBruto { get; set; }

    public decimal PorcDesc { get; set; }

    public decimal CostoinsumosMonOste { get; set; }

    public decimal CostoManobraMonOste { get; set; }

    public decimal CostoInsumosbrutoMonOste { get; set; }

    public decimal CostoManobraBrutoMonOste { get; set; }

    public string? IdComponente { get; set; }

    public int? IdAccion { get; set; }

    public string? IdCodigoFalla { get; set; }

    public string? ComponenteReclamado { get; set; }

    public string? ObservacionesGarantia { get; set; }

    public bool GarantiaComponente { get; set; }

    public int? DiasUltimoTrabajo { get; set; }

    public int IdPosPieza { get; set; }

    public int IdDetalleOrden { get; set; }

    public int Consecutivo { get; set; }

    public decimal? CostoInsumosTm { get; set; }

    public decimal? CostoManoObraTm { get; set; }

    public decimal? CostoInsumosBrutoTm { get; set; }

    public decimal? CostoManoObraBrutoTm { get; set; }

    public virtual MttoAccione? IdAccionNavigation { get; set; }

    public virtual MttoCodigosFalla? IdCodigoFallaNavigation { get; set; }

    public virtual MttoComponente? IdComponenteNavigation { get; set; }

    public virtual InventarioBienesSer InventarioBienesSer { get; set; } = null!;
}
