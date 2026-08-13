using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AccidentesEvaluacion
{
    public int IdArea { get; set; }

    public int IdAccidente { get; set; }

    public string Responsable { get; set; } = null!;

    public int? IdCausa { get; set; }

    public int? LesionadosEmpresa { get; set; }

    public int? LesionadosOtros { get; set; }

    public int? MuertesEmpresa { get; set; }

    public int? MuertesOtros { get; set; }

    public decimal? DaniosPropios { get; set; }

    public decimal? DaniosAjenos { get; set; }

    public decimal? OtrosGastos { get; set; }

    public decimal? CubiertoPorEmpresa { get; set; }

    public decimal? CubiertoPorSeguro { get; set; }

    public decimal? CubiertoPorTerceros { get; set; }

    public decimal? CubiertoPorOterceros { get; set; }

    public string? Destino { get; set; }

    public string? NoOrden { get; set; }

    public int? DiasTaller { get; set; }

    public int? DiasRetraso { get; set; }

    public DateTime? FEntrada { get; set; }

    public DateTime? FPrometida { get; set; }

    public DateTime? FSalida { get; set; }

    public string? BajaUnidad { get; set; }

    public decimal? RecCantidad { get; set; }

    public string? RecMotivo { get; set; }

    public int? IdAreaorden { get; set; }

    public virtual Accidente Accidente { get; set; } = null!;

    public virtual AccidentesCausa? IdCausaNavigation { get; set; }
}
