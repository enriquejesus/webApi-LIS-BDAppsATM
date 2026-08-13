using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaDocumentacionAduanera
{
    public int NoGuia { get; set; }

    public int IdArea { get; set; }

    public int IdDocumentoAduanero { get; set; }

    public string? NumeroPedimento { get; set; }

    public string? NumDoctoAduanero { get; set; }

    public string? RfcImportador { get; set; }

    public int? ConsecutivoFact { get; set; }

    public int IdDocAduanero { get; set; }
}
