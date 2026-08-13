using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespImporttodesp
{
    public int IdConsecutivo { get; set; }

    public string Tipopaquete { get; set; } = null!;

    public int? Idmensaje { get; set; }

    public string? Mensaje { get; set; }

    public string? Zipcode { get; set; }

    public string? Recvdate { get; set; }

    public string? Recvtime { get; set; }

    public string? Msgdate { get; set; }

    public string? Msgtime { get; set; }

    public string? Posdate { get; set; }

    public string? Postime { get; set; }

    public int? Prioridad { get; set; }

    public string? NumAntena { get; set; }

    public string? Nombreantena { get; set; }

    public string? Posicion { get; set; }

    public decimal? Poslat { get; set; }

    public decimal? Poslon { get; set; }

    public string? StatusQt { get; set; }

    public string? Timezone { get; set; }

    public string? Ignition { get; set; }

    public string Sistemaorigen { get; set; } = null!;

    public string? ClaveMacro { get; set; }

    public string? Tipomacro { get; set; }

    public string? Detmacro { get; set; }

    public int StatusRegistro { get; set; }

    public string? Acuserecibo { get; set; }

    public int? Desttype { get; set; }

    public int Velocidad { get; set; }

    public int Angulo { get; set; }

    public string Direccion { get; set; } = null!;

    public DateTime? Fechaeta { get; set; }

    public int DistFaltante { get; set; }
}
