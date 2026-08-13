using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalNominainterfase
{
    public int TipoInterfase { get; set; }

    public string Batch { get; set; } = null!;

    public int Consecutivo { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string Nombre { get; set; } = null!;

    public string? DescConcepto { get; set; }

    public int IdConcepto { get; set; }

    public int KmsLleno { get; set; }

    public int KmsVacio { get; set; }

    public int TotalKms { get; set; }

    public decimal MontoConcepto1 { get; set; }

    public decimal MontoConcepto2 { get; set; }

    public int Periodo { get; set; }

    public int Anio { get; set; }

    public int Status { get; set; }

    public int TipoDoc { get; set; }

    public int IdAreadoc { get; set; }

    public int IdDoc { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public int IdPersonal { get; set; }
}
