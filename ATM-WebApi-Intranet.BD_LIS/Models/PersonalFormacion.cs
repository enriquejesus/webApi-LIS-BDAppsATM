using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalFormacion
{
    public int IdFormacion { get; set; }

    public int IdPersonal { get; set; }

    public int IdTipoformacion { get; set; }

    public string Institucion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Periodo { get; set; } = null!;

    public int Certificado { get; set; }

    public string Observaciones { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual PersonalTipoformacion IdTipoformacionNavigation { get; set; } = null!;
}
