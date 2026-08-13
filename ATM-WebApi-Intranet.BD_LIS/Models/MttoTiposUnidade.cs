using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTiposUnidade
{
    public int IdTipoUnidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? NoLlantas { get; set; }

    public int? NoEjes { get; set; }

    public string NoImagen { get; set; } = null!;

    public string? IdCiclo { get; set; }

    public string? TipoCombustible { get; set; }

    public decimal? TonelajeMax { get; set; }

    public decimal? TonelajePorEje { get; set; }

    public decimal? CargaMaxima { get; set; }

    public decimal? PesoBruto { get; set; }

    public string? UnidadTonMax { get; set; }

    public int? RequiereDolly { get; set; }

    public decimal PresupuestoAnual { get; set; }

    public string? UnidadNegocio { get; set; }

    public byte[]? EsquemaCondsEntrega { get; set; }

    public int? IdMttoExpress { get; set; }

    public string? KmsHrs { get; set; }

    public byte? LimiteVelocidad { get; set; }

    public int? IdTipoRemolque { get; set; }

    public string? ConfiguracionAutotransporte { get; set; }

    public int? IdParteTransporte { get; set; }

    public int TipoClasificacion { get; set; }

    public decimal? PesoVehicular { get; set; }

    public virtual ICollection<DespConvenioAnticipoRutum> DespConvenioAnticipoRuta { get; set; } = new List<DespConvenioAnticipoRutum>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual MttoExpress? IdMttoExpressNavigation { get; set; }

    public virtual SatParteTransporte? IdParteTransporteNavigation { get; set; }

    public virtual SatTipoRemolque? IdTipoRemolqueNavigation { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<TraficoSalarioUnidkm> TraficoSalarioUnidkms { get; set; } = new List<TraficoSalarioUnidkm>();
}
