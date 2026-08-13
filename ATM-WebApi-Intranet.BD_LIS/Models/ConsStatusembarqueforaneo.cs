using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsStatusembarqueforaneo
{
    public int IdStatusembforaneo { get; set; }

    public string Statusembfor { get; set; } = null!;

    public string DescStatusembfor { get; set; } = null!;

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneos { get; set; } = new List<ConsEmbarqueforaneo>();
}
