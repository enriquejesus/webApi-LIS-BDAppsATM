using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatRegimenFiscal
{
    public int IdRegimenFiscal { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool AplicaFisica { get; set; }

    public bool AplicaMoral { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<FiscalCliente> FiscalClientes { get; set; } = new List<FiscalCliente>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();
}
