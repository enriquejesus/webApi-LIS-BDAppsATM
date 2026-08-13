using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTransportistum
{
    public int IdTransportista { get; set; }

    public string NumTransportista { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int Propio { get; set; }

    public virtual ICollection<DespRemolquecontrol> DespRemolquecontrolIdTransportistaExpoNavigations { get; set; } = new List<DespRemolquecontrol>();

    public virtual ICollection<DespRemolquecontrol> DespRemolquecontrolIdTransportistaImpoNavigations { get; set; } = new List<DespRemolquecontrol>();
}
