using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalTipoContrato
{
    public int IdTipoContrato { get; set; }

    public string ClaveSat { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();
}
