using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaEnvio
{
    public int IdAlarma { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Frecuencia { get; set; } = null!;

    public DateTime SigEnvio { get; set; }

    public DateTime? Hora { get; set; }

    public int IdVentana { get; set; }

    public int IdVista { get; set; }

    public int? AlarmaActiva { get; set; }

    public string? Para { get; set; }

    public string? Cc { get; set; }

    public string? Bcc { get; set; }

    public string? Subject { get; set; }

    public string? Mensaje { get; set; }

    public string TipoAlarma { get; set; } = null!;

    public string? RutaExportacion { get; set; }

    public int FrecuenciaCantidad { get; set; }

    public int Encoding { get; set; }

    public virtual ICollection<AlarmaEnviodet> AlarmaEnviodets { get; set; } = new List<AlarmaEnviodet>();

    public virtual Ventana IdVentanaNavigation { get; set; } = null!;

    public virtual Vistum IdVistaNavigation { get; set; } = null!;
}
