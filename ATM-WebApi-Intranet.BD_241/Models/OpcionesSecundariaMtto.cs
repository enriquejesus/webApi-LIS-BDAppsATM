using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class OpcionesSecundariaMtto
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<RegistrosMtto> RegistrosMttos { get; set; } = new List<RegistrosMtto>();
}
