using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTransferSol
{
    public int IdTransferSol { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Cantidad { get; set; }

    public int IdAreaSalida { get; set; }

    public int IdAlmacenSalida { get; set; }

    public int IdAreaDestino { get; set; }

    public int IdAlmacenDestino { get; set; }

    public int EdoDoc { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public int IdIngreso { get; set; }

    public int? IdTransferencia { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual GeneralDepartamento GeneralDepartamentoNavigation { get; set; } = null!;

    public virtual InventarioTransfer? InventarioTransfer { get; set; }
}
