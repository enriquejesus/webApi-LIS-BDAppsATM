using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralFormula
{
    public int IdFormula { get; set; }

    public int IdContexto { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Operador1 { get; set; } = null!;

    public string Operando { get; set; } = null!;

    public string Operador2 { get; set; } = null!;

    public int TipoFormula { get; set; }

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionals { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<DespConvenioAnticipodet> DespConvenioAnticipodets { get; set; } = new List<DespConvenioAnticipodet>();
}
