using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContratoDetAlianza
{
    public int IdContratoalianza { get; set; }

    public string Transportista { get; set; } = null!;

    public decimal PorcParticipacion { get; set; }

    public int IdContrato { get; set; }

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;
}
