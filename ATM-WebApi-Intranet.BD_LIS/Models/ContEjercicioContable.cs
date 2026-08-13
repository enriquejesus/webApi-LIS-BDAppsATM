using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContEjercicioContable
{
    public int IdEjercicio { get; set; }

    public string? Descripcion { get; set; }

    public int Status { get; set; }

    public virtual ICollection<ContabilidadPeriodo> ContabilidadPeriodos { get; set; } = new List<ContabilidadPeriodo>();
}
