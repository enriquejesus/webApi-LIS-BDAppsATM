using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTrayecto
{
    public int IdTrayecto { get; set; }

    public string Nombre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int IdTiposervicio { get; set; }

    public int IdSucursalorigen { get; set; }

    public int IdSucursaldestino { get; set; }

    public string Tiempomaximo { get; set; } = null!;

    public virtual ICollection<ConsTrayectodet> ConsTrayectodets { get; set; } = new List<ConsTrayectodet>();

    public virtual GeneralArea IdSucursaldestinoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalorigenNavigation { get; set; } = null!;

    public virtual ConsTiposervicio IdTiposervicioNavigation { get; set; } = null!;
}
