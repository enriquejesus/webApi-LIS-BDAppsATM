using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoInventarioBienesSerDInsumo
{
    public int IdArea { get; set; }

    public int IdVale { get; set; }

    public string IdComponente { get; set; } = null!;

    public int IdAccion { get; set; }

    public string IdCodigoFalla { get; set; } = null!;

    public string IdComprasInsumos { get; set; } = null!;

    public decimal? CantidadInsumo { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? CantidadDevuelta { get; set; }

    public string? PoDescInsumo { get; set; }

    public string? VendorNum { get; set; }

    public decimal? CantidadSolicitada { get; set; }

    public decimal? IdValeRecep { get; set; }

    public int? GrupoContable { get; set; }

    public string? InsumoReclamado { get; set; }

    public string? ObservacionesGarantia { get; set; }

    public int KmsGarantia { get; set; }

    public int DiasGarantia { get; set; }

    public bool AplicaGarantia { get; set; }

    public int? IdSeguimientoGarantia { get; set; }

    public int? IdAlmacenOste { get; set; }

    public virtual ComprasInsumo IdComprasInsumosNavigation { get; set; } = null!;
}
