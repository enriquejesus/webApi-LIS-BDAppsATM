using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasCondpago
{
    public int IdCondpago { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? DiasPlazo { get; set; }

    public string Estatus { get; set; } = null!;
}
