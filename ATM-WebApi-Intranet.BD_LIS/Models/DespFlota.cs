using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFlota
{
    public int IdFlota { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Alarmas { get; set; }

    public string QtracsGroupnum { get; set; } = null!;

    public int TraficoLocalForaneo { get; set; }

    public int? IdAreaflota { get; set; }

    public string Estatus { get; set; } = null!;

    public int? IdTipoOperacion { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();
}
