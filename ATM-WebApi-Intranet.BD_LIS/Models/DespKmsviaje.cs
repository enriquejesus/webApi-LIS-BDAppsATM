using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespKmsviaje
{
    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int? KmsInicio { get; set; }

    public int? KmsFinal { get; set; }
}
