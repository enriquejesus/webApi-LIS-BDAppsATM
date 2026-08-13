using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoAuxiliorutum
{
    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public string? Calle { get; set; }

    public string? EntreCalle { get; set; }

    public string? YentreCalle { get; set; }

    public string? DelegMunic { get; set; }

    public string? Colonia { get; set; }

    public string? DescFalla { get; set; }

    public string? Referencia { get; set; }

    public DateTime? FechaIniaux { get; set; }

    public int? IdRuta { get; set; }

    public string? Ruta { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaEdoDoc { get; set; }
}
