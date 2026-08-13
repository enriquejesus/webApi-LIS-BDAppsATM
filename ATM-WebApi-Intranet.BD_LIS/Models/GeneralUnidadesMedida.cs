using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralUnidadesMedida
{
    public string IdUnidadMedida { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? PoUnitOfMeasure { get; set; }
}
