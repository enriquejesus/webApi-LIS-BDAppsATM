using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoAreataller
{
    public int IdAreataller { get; set; }

    public int IdArea { get; set; }

    public string NumAreataller { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();
}
