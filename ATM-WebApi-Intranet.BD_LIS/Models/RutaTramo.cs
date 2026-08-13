using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RutaTramo
{
    public int IdRuta { get; set; }

    public string DescRuta { get; set; } = null!;

    public int OrigenRuta { get; set; }

    public int DestinoRuta { get; set; }

    public int KmsRuta { get; set; }

    public decimal TiempoRuta { get; set; }

    public string? Activa { get; set; }

    public int IdTramo { get; set; }

    public string DescTramo { get; set; } = null!;

    public int ConsecutivoRuta { get; set; }
}
