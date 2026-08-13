using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioKit
{
    public int IdArea { get; set; }

    public int IdArticulo { get; set; }

    public int IdKit { get; set; }

    public string? Descripcion { get; set; }

    public string? Stock { get; set; }

    public decimal? IdPersonal { get; set; }

    public string? NumPersonal { get; set; }

    public string? NomPersonal { get; set; }

    public string? NumCc { get; set; }

    public virtual ICollection<InventarioKitInsumo> InventarioKitInsumos { get; set; } = new List<InventarioKitInsumo>();
}
