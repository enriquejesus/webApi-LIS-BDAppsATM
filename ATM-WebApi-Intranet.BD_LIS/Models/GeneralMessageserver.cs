using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralMessageserver
{
    public int Idmensaje { get; set; }

    public int Idlenguaje { get; set; }

    public string Mensaje1 { get; set; } = null!;

    public string? Mensaje2 { get; set; }

    public string? Detmensaje { get; set; }

    public string? Dettecnico { get; set; }

    public int Tipoboton { get; set; }

    public int? Posmensajedin { get; set; }

    public int IdProducto { get; set; }

    public int IdTipomensaje { get; set; }

    public string? IdClasificacion { get; set; }
}
