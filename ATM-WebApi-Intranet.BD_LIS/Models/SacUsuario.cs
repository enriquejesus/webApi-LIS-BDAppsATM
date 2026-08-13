using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SacUsuario
{
    public int IdSacusuario { get; set; }

    public string NomUsuario { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string? IdIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string Status { get; set; } = null!;

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual ICollection<Cliente> IdClientes { get; set; } = new List<Cliente>();
}
