using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Qspvehicle
{
    public Guid VehicleId { get; set; }

    public string? UniqueId { get; set; }

    public string? DisplayName { get; set; }

    public string? Description { get; set; }
}
