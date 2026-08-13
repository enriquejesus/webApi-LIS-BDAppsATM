using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoConfigarchivo
{
    public int IdConfig { get; set; }

    public string NombreConfig { get; set; } = null!;

    public string Path { get; set; } = null!;

    public string Extension { get; set; } = null!;

    public string Extensionsalida { get; set; } = null!;

    public int IdTipo { get; set; }

    public int? IdBco { get; set; }

    public int EsInterbancario { get; set; }

    public int TieneConveniocie { get; set; }

    public string? ClaveTipoOperacion { get; set; }

    public string? EgresoIngreso { get; set; }

    public string StatusConfig { get; set; } = null!;

    public int Agrupado { get; set; }

    public string? NaturalezaArchivo { get; set; }

    public int? CaracteristicaArchivo { get; set; }

    public string? TipoMovimiento { get; set; }

    public string? DescripcionArchivo { get; set; }

    public int? TipoContabilizacion { get; set; }

    public int? TipoAutomatizacion { get; set; }

    public string? CuentaBancodestino { get; set; }

    public int IdComprobantefiscal { get; set; }

    public string ClaveOperacion { get; set; } = null!;

    public string Disponibilidad { get; set; } = null!;

    public string CompFiscalEnEdoCta { get; set; } = null!;

    public int? TipoExportacion { get; set; }

    public int? IdBancosat { get; set; }

    public int? IdLayout { get; set; }

    public virtual ICollection<BancoChequeTransfdet> BancoChequeTransfdets { get; set; } = new List<BancoChequeTransfdet>();

    public virtual ICollection<BancoCheque> BancoCheques { get; set; } = new List<BancoCheque>();

    public virtual ICollection<BancoConfigarchivoDet> BancoConfigarchivoDets { get; set; } = new List<BancoConfigarchivoDet>();

    public virtual BancoBancoBancosat? IdBancosatNavigation { get; set; }

    public virtual BancoBanco? IdBcoNavigation { get; set; }

    public virtual BancoLayout? IdLayoutNavigation { get; set; }
}
