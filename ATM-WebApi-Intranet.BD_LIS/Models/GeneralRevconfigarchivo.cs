using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralRevconfigarchivo
{
    public int IdConfig { get; set; }

    public string? NombreConfig { get; set; }

    public string? Path { get; set; }

    public string? PathDest { get; set; }

    public string Extension { get; set; } = null!;

    public string? Extensionsalida { get; set; }

    public int? IdFraccion { get; set; }

    public int? TipoInterfase { get; set; }

    public string? DamTabla { get; set; }

    public int IndicaSeparador { get; set; }

    public bool UsarCasetaPadre { get; set; }

    public virtual ICollection<GeneralRevconfigarchivoDet> GeneralRevconfigarchivoDets { get; set; } = new List<GeneralRevconfigarchivoDet>();

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual ICollection<TraficoCatiaveunidoper> TraficoCatiaveunidopers { get; set; } = new List<TraficoCatiaveunidoper>();
}
