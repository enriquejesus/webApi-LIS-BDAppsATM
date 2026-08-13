using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoUnidadesAdicional
{
    public string IdUnidad { get; set; } = null!;

    public string? Submarca { get; set; }

    public string? Llantas { get; set; }

    public string? ConfigSct { get; set; }

    public string? Diferencial { get; set; }

    public string? Torque { get; set; }

    public string? NoTanques { get; set; }

    public string? AutonomiaLts { get; set; }

    public string? ReservaLts { get; set; }

    public string? Caja { get; set; }

    public string Ticketcar { get; set; } = null!;

    public string? Configuracion { get; set; }

    public string? Estado { get; set; }

    public bool Arrendada { get; set; }

    public string? Arrendadora { get; set; }

    public int PosVelocidad { get; set; }

    public int PosAngulo { get; set; }

    public string PosDireccion { get; set; } = null!;

    public DateTime? Fechaeta { get; set; }

    public int DistFaltante { get; set; }

    public decimal RendimientoVacio { get; set; }

    public int AlertPrevEsc1 { get; set; }

    public int AlertPrevEsc2 { get; set; }

    public int AlertPrevEsc3 { get; set; }

    public int AlertPrevEsc4 { get; set; }

    public string? NumEcoPemex { get; set; }

    public int? IdLineaTransportista { get; set; }

    public string? AseguradoraMedioambiente { get; set; }

    public string? NumPolizaMedioambiente { get; set; }

    public string? ImEconoNumb { get; set; }

    public virtual DespLinea? IdLineaTransportistaNavigation { get; set; }
}
