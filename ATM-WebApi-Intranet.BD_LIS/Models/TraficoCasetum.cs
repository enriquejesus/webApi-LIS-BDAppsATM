using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetum
{
    public int IdCaseta { get; set; }

    public string DescCaseta { get; set; } = null!;

    public string? TarjetaLlave { get; set; }

    public int? IdProveedor { get; set; }

    public string? Caseta { get; set; }

    public string? Vale { get; set; }

    public DateTime? FechaAplicacion { get; set; }

    public decimal? Porcentaje { get; set; }

    public decimal? Fijo { get; set; }

    public string? StatusDocto { get; set; }

    public string? NombreCaseta { get; set; }

    public decimal? PorcIva { get; set; }

    public bool Multi { get; set; }

    public string? Puente { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdIva { get; set; }

    public virtual ICollection<DespAsignacionCasetum> DespAsignacionCaseta { get; set; } = new List<DespAsignacionCasetum>();

    public virtual ICollection<DespPuntointere> DespPuntointeres { get; set; } = new List<DespPuntointere>();

    public virtual ICollection<DespRamalCasetum> DespRamalCaseta { get; set; } = new List<DespRamalCasetum>();

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual TraficoProveedorCasetum? IdProveedorNavigation { get; set; }

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCasetaCarril> TraficoCasetaCarrils { get; set; } = new List<TraficoCasetaCarril>();

    public virtual ICollection<TraficoCasetaPadre> TraficoCasetaPadres { get; set; } = new List<TraficoCasetaPadre>();

    public virtual ICollection<TraficoCasetaviaje> TraficoCasetaviajes { get; set; } = new List<TraficoCasetaviaje>();

    public virtual ICollection<TraficoRenglonCasetum> TraficoRenglonCaseta { get; set; } = new List<TraficoRenglonCasetum>();

    public virtual ICollection<TraficoTramo> IdTramos { get; set; } = new List<TraficoTramo>();
}
