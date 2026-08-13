using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContratoPrestacionServicio
{
    public int IdCondicion { get; set; }

    public string? NombreCondicion { get; set; }

    public string? DescCondicion { get; set; }
}
