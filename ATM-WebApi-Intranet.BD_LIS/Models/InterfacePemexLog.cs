using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InterfacePemexLog
{
    public int IdRegistro { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public string CentroEmbarcador { get; set; } = null!;

    public DateTime FechaEmbarque { get; set; }

    public string Destino { get; set; } = null!;

    public DateTime FechaRecibo { get; set; }

    public string Transportista { get; set; } = null!;

    public string ClaveSiic { get; set; } = null!;

    public string Chofer { get; set; } = null!;

    public string Vehiculo { get; set; } = null!;

    public string Tonel { get; set; } = null!;

    public string TipoDocumento { get; set; } = null!;

    public string NumeroDocumento { get; set; } = null!;

    public string FolioEmbarque { get; set; } = null!;

    public string Producto { get; set; } = null!;

    public string Presentacion { get; set; } = null!;

    public decimal CargaVolumenA20 { get; set; }

    public decimal CargaVolumenANatural { get; set; }

    public decimal CargaTemperatura { get; set; }

    public decimal DescargaVolumenA20 { get; set; }

    public decimal DescargaVolumenANatural { get; set; }

    public decimal DescargaTemperatura { get; set; }

    public decimal Diferencia { get; set; }

    public int Estatus { get; set; }

    public string IdActualizo { get; set; } = null!;

    public DateTime FechaActualizo { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string Observaciones { get; set; } = null!;
}
