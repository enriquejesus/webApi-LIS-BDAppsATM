using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SimTempRequisicionMsg
{
    public int? IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string? PoRequisition { get; set; }

    public string? ErrNum { get; set; }

    public string? ErrMsg { get; set; }

    public string? ErrSystem { get; set; }

    public DateTime? ErrDate { get; set; }
}
