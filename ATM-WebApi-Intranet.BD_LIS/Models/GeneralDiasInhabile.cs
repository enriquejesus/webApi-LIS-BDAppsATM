using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralDiasInhabile
{
    public int IdDiaInhabil { get; set; }

    public DateOnly DiaInhabil { get; set; }
}
