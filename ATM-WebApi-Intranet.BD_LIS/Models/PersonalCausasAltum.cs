using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalCausasAltum
{
    public int IdCausaAlta { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();
}
