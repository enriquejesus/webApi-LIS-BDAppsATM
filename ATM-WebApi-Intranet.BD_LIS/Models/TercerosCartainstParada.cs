using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCartainstParada
{
    public int IdArea { get; set; }

    public int IdCarta { get; set; }

    public int IdCliente { get; set; }

    public string? Direccion { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Comentarios { get; set; }

    public virtual TercerosCartaInstruccione IdCartaNavigation { get; set; } = null!;
}
