using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAjusteListaDet
{
    public int IdDetalleLista { get; set; }

    public int IdLista { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public decimal? Conteo1 { get; set; }

    public decimal? Conteo2 { get; set; }

    public decimal? Conteo3 { get; set; }

    public virtual InventarioAjusteListum IdListaNavigation { get; set; } = null!;

    public virtual InventarioAlmacen InventarioAlmacen { get; set; } = null!;
}
