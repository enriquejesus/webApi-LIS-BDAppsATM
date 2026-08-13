using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ClienteTipoderol
{
    public int IdTiporol { get; set; }

    public string Rol { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ClienteRol> ClienteRols { get; set; } = new List<ClienteRol>();
}
