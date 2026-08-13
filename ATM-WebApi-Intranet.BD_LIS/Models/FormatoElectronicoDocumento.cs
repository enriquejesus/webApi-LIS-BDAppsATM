using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatoElectronicoDocumento
{
    public int Documento { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<FormatoElectronico> FormatoElectronicos { get; set; } = new List<FormatoElectronico>();
}
