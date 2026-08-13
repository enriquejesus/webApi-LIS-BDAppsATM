using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CCajasDocto
{
    public int IdCajasDocto { get; set; }

    public string? DescDocto { get; set; }

    public virtual ICollection<CCajasStatusDocto> CCajasStatusDoctos { get; set; } = new List<CCajasStatusDocto>();
}
