using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespBodega
{
    public int IdBodega { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdPlaza { get; set; }

    public string? Direccion { get; set; }

    public string? Tel { get; set; }

    public string? Fax { get; set; }

    public string? Contacto { get; set; }
}
