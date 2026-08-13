using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsultaVistaUsuario
{
    public int IdConsulta { get; set; }

    public int IdVista { get; set; }

    public int Consecutivo { get; set; }

    public int IdUsuario { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public int IdIngreso { get; set; }

    public DateTime FechaIngreso { get; set; }

    public int IdModifico { get; set; }

    public DateTime FechaModifico { get; set; }

    public virtual EstatusCatalogo EstatusNavigation { get; set; } = null!;

    public virtual Consultum IdConsultaNavigation { get; set; } = null!;

    public virtual Usuario IdIngresoNavigation { get; set; } = null!;

    public virtual Usuario IdModificoNavigation { get; set; } = null!;

    public virtual ConsultaVistum IdVistaNavigation { get; set; } = null!;
}
