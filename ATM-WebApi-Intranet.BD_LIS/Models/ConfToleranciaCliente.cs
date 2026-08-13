using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConfToleranciaCliente
{
    public int IdConfToleranciaCliente { get; set; }

    public int? IdCliente { get; set; }

    public int? IdProducto { get; set; }

    public decimal? ToleranciaOperador { get; set; }

    public decimal? Costo { get; set; }

    public int? IdConfToleranciaCalculo { get; set; }

    public int? IdConceptoDescuentoOperacion { get; set; }

    public int? IdConfToleranciaTipo { get; set; }

    public int? IdConfToleranciaEstatus { get; set; }
}
