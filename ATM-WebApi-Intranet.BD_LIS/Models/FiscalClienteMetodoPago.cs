using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalClienteMetodoPago
{
    public int IdMetodoPago { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public int IdVersion { get; set; }

    public bool IndPideNumcta { get; set; }

    public virtual ICollection<BancoCheque> BancoCheques { get; set; } = new List<BancoCheque>();

    public virtual ICollection<BancoMovimiento> BancoMovimientos { get; set; } = new List<BancoMovimiento>();

    public virtual ICollection<BancoTransferencium> BancoTransferenciumIdMetodoPagoDesNavigations { get; set; } = new List<BancoTransferencium>();

    public virtual ICollection<BancoTransferencium> BancoTransferenciumIdMetodoPagoOriNavigations { get; set; } = new List<BancoTransferencium>();

    public virtual SatVersionCfdi IdVersionNavigation { get; set; } = null!;

    public virtual ICollection<TraficoClienteDatosComppago> TraficoClienteDatosComppagos { get; set; } = new List<TraficoClienteDatosComppago>();

    public virtual ICollection<TraficoGuiaPago> TraficoGuiaPagos { get; set; } = new List<TraficoGuiaPago>();
}
