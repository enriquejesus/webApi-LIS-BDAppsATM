using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasAutorizacionNivelesUsuario
{
    public int Id { get; set; }

    public int IdNivel { get; set; }

    public string IdUsuario { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool Estatus { get; set; }

    public virtual ComprasAutorizacionNivele IdNivelNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
