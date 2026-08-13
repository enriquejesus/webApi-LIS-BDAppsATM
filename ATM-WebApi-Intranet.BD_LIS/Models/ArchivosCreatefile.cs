using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ArchivosCreatefile
{
    public int IdArchivo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string ComandoExec { get; set; } = null!;

    public string RutaCreacion { get; set; } = null!;

    public string ExtencionArchivo { get; set; } = null!;
}
