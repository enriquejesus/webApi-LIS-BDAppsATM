using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAgentead
{
    public int IdAgentead { get; set; }

    public string Nombre { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Contacto { get; set; } = null!;

    public int IdCliente { get; set; }

    public int? TipoAgente { get; set; }

    public string? Rfc { get; set; }

    public string? CodigoPostal { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public string? Email { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual DespTipoagentead? TipoAgenteNavigation { get; set; }

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();
}
