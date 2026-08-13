using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CValeProvisional
{
    public int IdValeProv { get; set; }

    public int NumValeProv { get; set; }

    public int IdArea { get; set; }

    public DateTime? FechaValeProv { get; set; }

    public int? NoConcepto { get; set; }

    public decimal? Cantidad { get; set; }

    public int? IdAutorizo { get; set; }

    public DateTime? FechaRecuperacion { get; set; }

    public int? DiasAtrazo { get; set; }

    public string? StatusVale { get; set; }

    public string? Alarma { get; set; }

    public string? Observaciones { get; set; }

    public int IdCaja { get; set; }

    public string? IdIngreso { get; set; }

    public string? NoPoliza { get; set; }

    public int? OrigenRecurso { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdAutoriza { get; set; }

    public DateTime? FechaRealRecuperacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public virtual ICollection<CValesNomina> CValesNominas { get; set; } = new List<CValesNomina>();

    public virtual CCaja IdCajaNavigation { get; set; } = null!;

    public virtual CConcepto? NoConceptoNavigation { get; set; }
}
