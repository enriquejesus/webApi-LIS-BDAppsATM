using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VLiqCompPolizaConceptosDuplicado
{
    public int NumPartida { get; set; }

    public string NumCuenta { get; set; } = null!;

    public string? ConceptoIndividual { get; set; }

    public string? Referencia { get; set; }

    public decimal MontoConcepto { get; set; }

    public string? Uuid { get; set; }

    public int IdPoliza { get; set; }

    public string? NoPoliza { get; set; }

    public int IdRecepfact { get; set; }

    public int Factura { get; set; }
}
