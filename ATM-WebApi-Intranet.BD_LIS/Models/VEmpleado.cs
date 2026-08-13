using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEmpleado
{
    public int EmployeeId { get; set; }

    public string? EmployeeNum { get; set; }

    public string FullName { get; set; } = null!;

    public string? Estado { get; set; }
}
