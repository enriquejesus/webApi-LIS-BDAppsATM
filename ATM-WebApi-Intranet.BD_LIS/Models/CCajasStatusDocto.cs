using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CCajasStatusDocto
{
    public int IdCajasStatus { get; set; }

    public string? StatusDocto { get; set; }

    public string? DescStatusDocto { get; set; }

    public int? IdCajasDocto { get; set; }

    public virtual CCajasDocto? IdCajasDoctoNavigation { get; set; }
}
