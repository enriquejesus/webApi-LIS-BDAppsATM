using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGpoautoriza
{
    public int IdGpoautoriza { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ComprasAutorizaciondet> ComprasAutorizaciondets { get; set; } = new List<ComprasAutorizaciondet>();

    public virtual ICollection<ComprasGpoautorizadet> ComprasGpoautorizadets { get; set; } = new List<ComprasGpoautorizadet>();
}
