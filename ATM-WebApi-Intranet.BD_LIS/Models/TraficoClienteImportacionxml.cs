using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteImportacionxml
{
    public int Id { get; set; }

    public int IdCliente { get; set; }

    public int? IdSerieguia { get; set; }

    public virtual TraficoSerieGuium? IdSerieguiaNavigation { get; set; }
}
