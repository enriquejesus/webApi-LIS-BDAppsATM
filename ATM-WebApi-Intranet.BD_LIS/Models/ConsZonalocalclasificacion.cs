using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsZonalocalclasificacion
{
    public int IdZonaclasificacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ConsZonalocal> ConsZonalocals { get; set; } = new List<ConsZonalocal>();
}
