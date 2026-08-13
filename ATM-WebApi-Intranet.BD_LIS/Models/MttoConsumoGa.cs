using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoConsumoGa
{
    public string IdUnidad { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int Kms { get; set; }

    public string? Referencia { get; set; }

    public decimal ConsumoCombustible { get; set; }

    public decimal ConsumoAceite { get; set; }

    public decimal? CostoCombustible { get; set; }

    public decimal? CostoAceite { get; set; }

    public int? KmsRecorridos { get; set; }

    public int? CentroCosto { get; set; }

    public decimal PrecioCombustible { get; set; }

    public decimal PrecioAceite { get; set; }

    public int? Vueltas { get; set; }

    public int? IdConstanque2 { get; set; }

    public int IdAreaunidad { get; set; }

    public int IdDeptounidad { get; set; }

    public decimal? KmsAcumulados { get; set; }

    public int? NoMedidor { get; set; }

    public int? Lineabase { get; set; }

    public int? DocIngreso { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public decimal Hrs { get; set; }

    public decimal HrsAcumuladas { get; set; }

    public decimal HrsTrabajadas { get; set; }

    public int Consecutivo { get; set; }

    public decimal? ConsumoLubricante { get; set; }

    public decimal? PrecioLubricante { get; set; }

    public string? TipoLubricante { get; set; }

    public decimal? ReferenciaHrs { get; set; }

    public decimal? ReferenciaSegundoMedidor { get; set; }

    public int? IdMultiEmpresaUnidad { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
