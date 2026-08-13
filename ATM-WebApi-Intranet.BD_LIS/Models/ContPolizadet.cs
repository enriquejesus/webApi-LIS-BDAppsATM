using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizadet
{
    public int IdPoliza { get; set; }

    public int IdConsecutivo { get; set; }

    public int NumPartida { get; set; }

    public int IdCuenta { get; set; }

    public string? ConceptoIndividual { get; set; }

    public decimal MmCargo { get; set; }

    public decimal MmAbono { get; set; }

    public string? Referencia { get; set; }

    public string? OpcionMenu { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int IdCentrocosto { get; set; }

    public string Centrocosto { get; set; } = null!;

    public string? NumFactura { get; set; }

    public int IdMovFiscal { get; set; }

    public int Anular { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? IdTipoperacion { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? TipoMonto { get; set; }

    public int? Deducible { get; set; }

    public string? Uuid { get; set; }

    public int? IdFactura { get; set; }

    public int? IdXml { get; set; }

    public int? IdBasectrocosto { get; set; }

    public string? UuidPagos { get; set; }

    public string GuiaCancelada { get; set; } = null!;

    public string? IdPkDocorigen { get; set; }

    public string? IdPk2Docorigen { get; set; }

    public string? IdPk3Docorigen { get; set; }

    public virtual ICollection<ContPolizadetCentrocosto> ContPolizadetCentrocostos { get; set; } = new List<ContPolizadetCentrocosto>();

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual DwFiscal IdMovFiscalNavigation { get; set; } = null!;

    public virtual ContPoliza IdPolizaNavigation { get; set; } = null!;
}
