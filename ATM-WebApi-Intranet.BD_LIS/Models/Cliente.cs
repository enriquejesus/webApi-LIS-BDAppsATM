using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Domicilio { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string NumCliente { get; set; } = null!;

    public string Rfc { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaModificacion { get; set; }

    public string IdModifico { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public virtual ClienteFactorimpuesto? ClienteFactorimpuesto { get; set; }

    public virtual ICollection<ClienteRol> ClienteRols { get; set; } = new List<ClienteRol>();

    public virtual ConsCliente? ConsCliente { get; set; }

    public virtual ICollection<ConsFactura> ConsFacturaIdClienteNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdDestinatarioNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdRemitenteNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdClientepagaNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdDestinatarioNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdRemitenteNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<EmailCondicione> EmailCondiciones { get; set; } = new List<EmailCondicione>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<RoutechPedido> RoutechPedidos { get; set; } = new List<RoutechPedido>();

    public virtual ICollection<SacUsuario> IdSacusuarios { get; set; } = new List<SacUsuario>();
}
