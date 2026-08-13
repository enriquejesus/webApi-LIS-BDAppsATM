using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadEvaluacionop
{
    public int IdEvaluacion { get; set; }

    public int IdPerfil { get; set; }

    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdOperador { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? UsuarioIngreso { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public string? UsuarioConfirmo { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public string? UsuarioCancelo { get; set; }

    public string? MotivoCancelacion { get; set; }

    public string Status { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual SeguridadPerfilEvaluacionop IdPerfilNavigation { get; set; } = null!;

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;

    public virtual SeguridadUsuario? UsuarioCanceloNavigation { get; set; }

    public virtual SeguridadUsuario? UsuarioConfirmoNavigation { get; set; }

    public virtual SeguridadUsuario? UsuarioIngresoNavigation { get; set; }
}
