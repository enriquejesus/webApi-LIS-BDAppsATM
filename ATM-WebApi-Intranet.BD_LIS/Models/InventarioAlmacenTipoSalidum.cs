using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAlmacenTipoSalidum
{
    public int IdTipoSalida { get; set; }

    public string Descripcion { get; set; } = null!;

    public int Estatus { get; set; }

    public virtual ICollection<InventarioSalidasDir> InventarioSalidasDirs { get; set; } = new List<InventarioSalidasDir>();

    public virtual ICollection<InventarioValePrestamo> InventarioValePrestamos { get; set; } = new List<InventarioValePrestamo>();
}
