using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteRegimenFiscal
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public bool Estatus { get; set; }
}
