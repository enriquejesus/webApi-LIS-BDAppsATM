using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalNomina
{
    public int IdNomina { get; set; }

    public int IdArea { get; set; }

    public string NumNomina { get; set; } = null!;

    public DateTime PeriodoInicial { get; set; }

    public DateTime PeriodoFinal { get; set; }

    public DateTime FechaNomina { get; set; }

    public int Status { get; set; }

    public string Observaciones { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdAutorizo { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual ICollection<TlocalNominaMov> TlocalNominaMovs { get; set; } = new List<TlocalNominaMov>();
}
