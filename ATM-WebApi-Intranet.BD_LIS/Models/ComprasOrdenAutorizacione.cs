using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenAutorizacione
{
    public int IdAutorizacion { get; set; }

    public int IdAreaCompra { get; set; }

    public int IdOrdenCompra { get; set; }

    public int IdPersonalAutoriza { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int IdNivel { get; set; }

    public string? Autorizacion { get; set; }

    public string AutorizacionActual { get; set; } = null!;

    public string? Comentarios { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaAutorizacion { get; set; }

    public int OrdenAutorizacion { get; set; }

    public string? CorreoEnviado { get; set; }

    public virtual GeneralArea IdAreaCompraNavigation { get; set; } = null!;

    public virtual ComprasAutorizacionNivele IdNivelNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalAutorizaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
