using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalCatalogoTurno
{
    public int IdTurno { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime HoraInicio { get; set; }

    public DateTime HoraFin { get; set; }

    public DateTime? HoraInicio2 { get; set; }

    public DateTime? HoraFin2 { get; set; }

    public decimal Tiempo { get; set; }

    public virtual ICollection<PersonalPersonal> IdPersonals { get; set; } = new List<PersonalPersonal>();
}
