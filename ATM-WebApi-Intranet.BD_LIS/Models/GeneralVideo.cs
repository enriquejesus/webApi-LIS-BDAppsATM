using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralVideo
{
    public int IdVideo { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? RutaFisica { get; set; }

    public int? IdVentana { get; set; }

    public string? Estatus { get; set; }

    public virtual GeneralVentana? IdVentanaNavigation { get; set; }
}
