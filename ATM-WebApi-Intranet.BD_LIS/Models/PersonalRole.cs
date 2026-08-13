using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalRole
{
    public int IdRol { get; set; }

    public string Rol { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<PersonalCatalogoCategorium> IdCategoria { get; set; } = new List<PersonalCatalogoCategorium>();
}
