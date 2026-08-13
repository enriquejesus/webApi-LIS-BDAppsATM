using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasEstructuravehiculo
{
    public int NoImagen { get; set; }

    public int Xpos { get; set; }

    public int Ypos { get; set; }

    public string Imagen { get; set; } = null!;

    public int NoLlantas { get; set; }

    public int NoEjes { get; set; }

    public string Imagenmini { get; set; } = null!;
}
