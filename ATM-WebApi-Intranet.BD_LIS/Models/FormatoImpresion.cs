using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatoImpresion
{
    public int IdFormato { get; set; }

    public int TipoFormato { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string IdModulo { get; set; } = null!;

    public string? PathDoc { get; set; }

    public string? StatusDoc { get; set; }

    public virtual ICollection<ConsFacturaimpresion> ConsFacturaimpresions { get; set; } = new List<ConsFacturaimpresion>();

    public virtual ICollection<DespFacturaimpresion> DespFacturaimpresions { get; set; } = new List<DespFacturaimpresion>();

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;
}
