using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonalPeriodicidad
{
    public int IdPeriodicidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string ClaveSat { get; set; } = null!;

    public virtual ICollection<RhoSolicitudPago> RhoSolicitudPagos { get; set; } = new List<RhoSolicitudPago>();
}
