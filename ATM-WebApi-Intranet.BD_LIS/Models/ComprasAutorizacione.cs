using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasAutorizacione
{
    public int IdOrdenCompra { get; set; }

    public int IdAreaCompra { get; set; }

    public int IdPersonaAutoriza { get; set; }

    public string? Autorizacion { get; set; }

    public string? Comentarios { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual PersonalPersonal IdPersonaAutorizaNavigation { get; set; } = null!;
}
