using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConveniosChrysler
{
    public int IdConvenio { get; set; }

    public string IdCpo { get; set; } = null!;

    public decimal Tarifa { get; set; }

    public decimal Cruce { get; set; }

    public int Status { get; set; }

    public string TipoServicio { get; set; } = null!;

    public string OrigenCodigo { get; set; } = null!;

    public string Remitente { get; set; } = null!;

    public string OrigenRfc { get; set; } = null!;

    public string OrigenDireccion { get; set; } = null!;

    public string DestinoCodigo { get; set; } = null!;

    public string Destinatario { get; set; } = null!;

    public string DestinoRfc { get; set; } = null!;

    public string DestinoDireccion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdTipoCliente { get; set; }

    public virtual ICollection<ConvenioChryslerVentana> ConvenioChryslerVentanas { get; set; } = new List<ConvenioChryslerVentana>();
}
