using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPagoContribucione
{
    public int IdPago { get; set; }

    public string FolioPago { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public string? FolioOperacion { get; set; }

    public int IdTipo { get; set; }

    public int IdPeriodicidad { get; set; }

    public string Periodo { get; set; } = null!;

    public string ReferenciaElaboracion { get; set; } = null!;

    public DateTime FechaPresentacion { get; set; }

    public DateTime FechaPago { get; set; }

    public string ReferenciaPago { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual ICollection<ContPagoContribucionesArchivo> ContPagoContribucionesArchivos { get; set; } = new List<ContPagoContribucionesArchivo>();

    public virtual ICollection<ContPagoContribucionesDet> ContPagoContribucionesDets { get; set; } = new List<ContPagoContribucionesDet>();

    public virtual ContPagoContribucionesPeriodicidad IdPeriodicidadNavigation { get; set; } = null!;

    public virtual ContPagoContribucionesTipo IdTipoNavigation { get; set; } = null!;
}
