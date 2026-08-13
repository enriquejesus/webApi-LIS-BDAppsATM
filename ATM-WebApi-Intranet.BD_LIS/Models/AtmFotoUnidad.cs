using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmFotoUnidad
{
    public string IdUnidad { get; set; } = null!;

    public byte[]? Foto1 { get; set; }

    public byte[]? Foto2 { get; set; }
}
