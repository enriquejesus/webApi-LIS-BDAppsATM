using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class RegistrosMtto
{
    public int IdRegistro { get; set; }

    public int IdOpcionPrincipal { get; set; }

    public int IdOpcionSecundaria { get; set; }

    public int IdOpcionTerciaria { get; set; }

    public string Unidad { get; set; } = null!;

    public string CambioEstatus { get; set; } = null!;

    public string Comentario { get; set; } = null!;

    public string Usuario { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public int? Odm { get; set; }

    public byte[]? ImgReferencia1 { get; set; }

    public byte[]? ImgReferencia2 { get; set; }

    public DateTime? FechaAcambio { get; set; }

    public DateTime? FechaImg2Ingreso { get; set; }

    public string? OpcionElegida { get; set; }

    public int? IdInspeccion { get; set; }

    public virtual InspeccionesPerimetrale? IdInspeccionNavigation { get; set; }

    public virtual OpcionesPrincipalesMtto IdOpcionPrincipalNavigation { get; set; } = null!;

    public virtual OpcionesSecundariaMtto IdOpcionSecundariaNavigation { get; set; } = null!;

    public virtual OpcionesTerciariaMtto IdOpcionTerciariaNavigation { get; set; } = null!;
}
