using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsStatuscorridum
{
    public int IdStatuscorrida { get; set; }

    public string Statuscorrida { get; set; } = null!;

    public virtual ICollection<ConsCorridum> ConsCorrida { get; set; } = new List<ConsCorridum>();
}
