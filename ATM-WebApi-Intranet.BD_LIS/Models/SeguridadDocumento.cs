using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadDocumento
{
    public decimal Area { get; set; }

    public decimal Almacen { get; set; }

    public string NoFolio { get; set; } = null!;

    public DateTime FechaEdoDoc { get; set; }

    public string EdoDoc { get; set; } = null!;

    public string TipoDoc { get; set; } = null!;

    public string DescDoc { get; set; } = null!;

    public string Usuario { get; set; } = null!;

    public string Nombre { get; set; } = null!;
}
