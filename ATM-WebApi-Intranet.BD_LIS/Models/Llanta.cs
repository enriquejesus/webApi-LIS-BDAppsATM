using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Llanta
{
    public string NoEconomico { get; set; } = null!;

    public string? NoSerie { get; set; }

    public string IdMarca { get; set; } = null!;

    public int IdTipo { get; set; }

    public string? Modelo { get; set; }

    public string? Medida { get; set; }

    public decimal Profundidad { get; set; }

    public string? TipoProfundidad { get; set; }

    public int? EjeRecomendado { get; set; }

    public int? PresionDireccion { get; set; }

    public int? PresionTraccion { get; set; }

    public int? PresionEjeLibre { get; set; }

    public int? Ponchaduras { get; set; }

    public int? Renovados { get; set; }

    public DateTime? FechaRenovado { get; set; }

    public string Estado { get; set; } = null!;

    public int? KmsAcumulados { get; set; }

    public string? Localizacion { get; set; }

    public string? IdUnidad { get; set; }

    public int? PosicionUnidad { get; set; }

    public int? IdArea { get; set; }

    public int? IdDepto { get; set; }

    public DateTime? FechaProfundidad { get; set; }

    public decimal? PrecioLlanta { get; set; }

    public decimal? CostosAcumulados { get; set; }

    public string? IdInsumo { get; set; }

    public string? Observaciones { get; set; }

    public int? PresionActual { get; set; }

    public string? EstadoInsumo { get; set; }

    public decimal? ProfundidadOriginal { get; set; }

    public int? KmsOriginal { get; set; }

    public DateTime? FechaKmsUnidadUltimo { get; set; }

    public int KmsUnidadUltimo { get; set; }

    public int IdMedida { get; set; }

    public int Original { get; set; }

    public int IdAreaLlanta { get; set; }

    public int IdCondicion { get; set; }

    public int Reparada { get; set; }

    public int Infprovisional { get; set; }

    public DateTime? FRegistro { get; set; }

    public DateTime? FechaDesecho { get; set; }

    public DateTime? FechaVentades { get; set; }

    public decimal PrecioVendida { get; set; }

    public string? IdUsuariovendiodes { get; set; }

    public DateTime? FechaVentadesSistema { get; set; }

    public string CasoTerminal { get; set; } = null!;

    public DateTime? FechaAjustada { get; set; }

    public decimal MontoAjuste { get; set; }

    public string? IdUsuarioajusto { get; set; }

    public DateTime? FechaAjustadaSistema { get; set; }

    public virtual LlantasCondicione IdCondicionNavigation { get; set; } = null!;

    public virtual LlantasMedida LlantasMedida { get; set; } = null!;

    public virtual ICollection<LlantasMvto> LlantasMvtos { get; set; } = new List<LlantasMvto>();

    public virtual ICollection<LlantasRenovado> LlantasRenovados { get; set; } = new List<LlantasRenovado>();

    public virtual ICollection<LlantasRevisionDetalle> LlantasRevisionDetalles { get; set; } = new List<LlantasRevisionDetalle>();

    public virtual ICollection<LlantasTalacha> LlantasTalachas { get; set; } = new List<LlantasTalacha>();

    public virtual LlantasTipo LlantasTipo { get; set; } = null!;

    public virtual ICollection<MttoSolicitudDetLlanta> MttoSolicitudDetLlanta { get; set; } = new List<MttoSolicitudDetLlanta>();
}
