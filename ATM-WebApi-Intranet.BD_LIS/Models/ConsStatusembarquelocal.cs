using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsStatusembarquelocal
{
    public int IdStatusemblocal { get; set; }

    public string Statusemblocal { get; set; } = null!;

    public string DescStatusemblocal { get; set; } = null!;

    public virtual ICollection<ConsEmbarquelocal> ConsEmbarquelocals { get; set; } = new List<ConsEmbarquelocal>();
}
