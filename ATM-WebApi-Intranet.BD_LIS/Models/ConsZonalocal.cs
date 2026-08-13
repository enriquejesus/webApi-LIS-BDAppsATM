using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsZonalocal
{
    public int IdZonalocal { get; set; }

    public string NumZonalocal { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int? IdZonaclasificacion { get; set; }

    public virtual ICollection<ConsTarifalocal> ConsTarifalocals { get; set; } = new List<ConsTarifalocal>();

    public virtual ICollection<ConsZonalocalplaza> ConsZonalocalplazas { get; set; } = new List<ConsZonalocalplaza>();

    public virtual ConsZonalocalclasificacion? IdZonaclasificacionNavigation { get; set; }
}
