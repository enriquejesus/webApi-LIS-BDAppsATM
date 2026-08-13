using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class OpcionesFalla
{
    public int Id { get; set; }

    public string FallaDescripcion { get; set; } = null!;
}
