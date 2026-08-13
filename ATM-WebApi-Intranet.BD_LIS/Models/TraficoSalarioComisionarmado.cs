using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioComisionarmado
{
    public int IdSalario { get; set; }

    public int Renglon { get; set; }

    public string? Combinacion { get; set; }

    public int IdTipoRuta { get; set; }

    public decimal Comision { get; set; }

    public int? Opcion { get; set; }

    public int IdArea { get; set; }

    public int? NoEjes { get; set; }

    public int? TipoUnidadmotriz { get; set; }

    public int? IdRuta { get; set; }

    public int? Fraccion { get; set; }

    public decimal? PesoIni { get; set; }

    public decimal? PesoFin { get; set; }

    public int IdTiporemolque1 { get; set; }

    public virtual TraficoSalario IdSalarioNavigation { get; set; } = null!;
}
