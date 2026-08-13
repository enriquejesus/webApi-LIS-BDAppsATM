using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemDaño
{
    public int IdConsecutivo { get; set; }

    public int? IdPatio { get; set; }

    public string? IdConspatio { get; set; }

    public string? IdRegistro { get; set; }

    public DateTime? Fecha { get; set; }

    public string? IdRemolque { get; set; }

    public string? IdLinea { get; set; }

    public string? Origen { get; set; }

    public int? Fundidos { get; set; }

    public int? Faltantes { get; set; }

    public int? Tronadas { get; set; }

    public int? Alambres { get; set; }

    public int? Frenadas { get; set; }

    public int? Ponchadas { get; set; }

    public int? Cambiadas { get; set; }

    public int? Manitas { get; set; }

    public int? Rota { get; set; }

    public int? Zoqueteras { get; set; }

    public int? Manivelas { get; set; }

    public int? Fugas { get; set; }

    public int? Bolsas { get; set; }

    public int? Tallones { get; set; }

    public string? Otros { get; set; }

    public string? Usuario { get; set; }

    public DateTime? FechaRep { get; set; }

    public string? UsuarioReparo { get; set; }

    public string? Proceso { get; set; }

    public string? UsuarioPro { get; set; }

    public DateTime? FechaPro { get; set; }

    public string? Status { get; set; }
}
