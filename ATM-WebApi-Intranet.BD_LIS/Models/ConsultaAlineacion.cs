using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsultaAlineacion
{
    public int IdAlineacion { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ConsultaAlineacionIdioma> ConsultaAlineacionIdiomas { get; set; } = new List<ConsultaAlineacionIdioma>();
}
