using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEvidencium
{
    public int IdEvidencia { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdEstatus { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public decimal PorcAvance { get; set; }

    public int Autorizado { get; set; }

    public string? IdAutorizo { get; set; }

    public DateTime? FechaAutorizo { get; set; }

    public string ReferenciaPend { get; set; } = null!;

    public int IdTipopend { get; set; }

    public virtual ICollection<DespEvidenciaDetalle> DespEvidenciaDetalles { get; set; } = new List<DespEvidenciaDetalle>();

    public virtual SeguridadUsuario? IdAutorizoNavigation { get; set; }

    public virtual DespEvidenciaEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual DespEvidenciaTipoautorizapend IdTipopendNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
