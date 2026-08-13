using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class QspImporttodesp
{
    public long IdConsecutivo { get; set; }

    public long? Idmensaje { get; set; }

    public string Tipopaquete { get; set; } = null!;

    public string? Zipcode { get; set; }

    public string? Recvdate { get; set; }

    public string? Recvtime { get; set; }

    public string Msgdate { get; set; } = null!;

    public string Msgtime { get; set; } = null!;

    public string? Posdate { get; set; }

    public string? Postime { get; set; }

    public Guid IdVehiculo { get; set; }

    public string? Posicion { get; set; }

    public decimal? Poslat { get; set; }

    public decimal? Poslon { get; set; }

    public string? Timezone { get; set; }

    public string? Ignition { get; set; }

    public string? Sistemaorigen { get; set; }

    public string? Mensaje { get; set; }

    public int? StatusRegistro { get; set; }

    public string? Acuserecibo { get; set; }

    public int? Desttype { get; set; }

    public bool? EnLis { get; set; }
}
