using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Accidentesfoto
{
    public int IdAreaaccidente { get; set; }

    public int IdAccidente { get; set; }

    public int IdFoto { get; set; }

    public byte[]? Fotoemp { get; set; }
}
