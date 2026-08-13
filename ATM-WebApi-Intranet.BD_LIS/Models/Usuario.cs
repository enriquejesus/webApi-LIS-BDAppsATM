using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NumUsuario { get; set; } = null!;

    public virtual ICollection<AlarmaAviso> AlarmaAvisoIdIngresoNavigations { get; set; } = new List<AlarmaAviso>();

    public virtual ICollection<AlarmaAviso> AlarmaAvisoIdModificoNavigations { get; set; } = new List<AlarmaAviso>();

    public virtual ICollection<Aviso> Avisos { get; set; } = new List<Aviso>();

    public virtual ICollection<ConsultaVistaUsuario> ConsultaVistaUsuarioIdIngresoNavigations { get; set; } = new List<ConsultaVistaUsuario>();

    public virtual ICollection<ConsultaVistaUsuario> ConsultaVistaUsuarioIdModificoNavigations { get; set; } = new List<ConsultaVistaUsuario>();

    public virtual ICollection<ConsultaVistum> ConsultaVistumIdIngresoNavigations { get; set; } = new List<ConsultaVistum>();

    public virtual ICollection<ConsultaVistum> ConsultaVistumIdModificoNavigations { get; set; } = new List<ConsultaVistum>();

    public virtual SeguridadUsuario NumUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Sugerencia> Sugerencia { get; set; } = new List<Sugerencia>();

    public virtual ICollection<GeneralDepartamento> GeneralDepartamentos { get; set; } = new List<GeneralDepartamento>();
}
