using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAjusteListum
{
    public int IdLista { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? IdVale { get; set; }

    public bool PreConteo { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual ICollection<InventarioAjusteListaDet> InventarioAjusteListaDets { get; set; } = new List<InventarioAjusteListaDet>();
}
