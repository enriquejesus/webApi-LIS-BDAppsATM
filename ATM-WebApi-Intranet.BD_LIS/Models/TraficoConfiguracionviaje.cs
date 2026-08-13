using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConfiguracionviaje
{
    public int IdConfiguracionviaje { get; set; }

    public string NumConfiguracionviaje { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Clasificacion { get; set; } = null!;

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<TraficoSalarioUnidkm> TraficoSalarioUnidkms { get; set; } = new List<TraficoSalarioUnidkm>();

    public virtual ICollection<TraficoSalarioUnidrutum> TraficoSalarioUnidruta { get; set; } = new List<TraficoSalarioUnidrutum>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();
}
