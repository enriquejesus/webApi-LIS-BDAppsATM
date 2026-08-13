using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalTodo
{
    public int IdPersonal { get; set; }

    public byte[]? FotoPersonal { get; set; }

    public byte[]? FirmaPersonal { get; set; }

    public int IdCategoria { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? IdAreataller { get; set; }

    public int IdArea { get; set; }

    public int? IdDepto { get; set; }

    public int? CantHijos { get; set; }

    public int? StatusFoto { get; set; }

    public int? StatusFirma { get; set; }

    public int? PorcentRetDescuent { get; set; }

    public int KmsAcum { get; set; }

    public int? IdEmpresa { get; set; }

    public int? Tipousuario { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public DateTime? FechaSaleVac { get; set; }

    public DateTime? FechaRegresoVac { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaVenclicencia { get; set; }

    public DateTime? FechaVenctarjetaimss { get; set; }

    public DateTime? FechaVencpoliza { get; set; }

    public DateTime? FechaBaja { get; set; }

    public DateTime? FechaAntiguedad { get; set; }

    public DateTime? FechaVenclincencia { get; set; }

    public decimal? PolizaBenef1porcent { get; set; }

    public decimal? PolizaBenef2porcent { get; set; }

    public decimal? PolizaBenef3porcent { get; set; }

    public decimal? PolizaBenef4porcent { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? DescripcionEnfermedad { get; set; }

    public string? NivelEscolar { get; set; }

    public string? Experiencia { get; set; }

    public string? Rfc { get; set; }

    public string? Sar { get; set; }

    public string? Imss { get; set; }

    public string? NombreConyuge { get; set; }

    public string? PersonalAlias { get; set; }

    public string? NombreConyugue { get; set; }

    public string? NombrePadre { get; set; }

    public string? NombreMadre { get; set; }

    public string? FolioLicencia { get; set; }

    public string? TipoLicencia { get; set; }

    public string? Cp { get; set; }

    public string? ClinicaImss { get; set; }

    public string? DireccionClinicaimss { get; set; }

    public string? LugarNacimiento { get; set; }

    public string? Poliza { get; set; }

    public string? PolizaInciso { get; set; }

    public string? PolizaBenef1parentesco { get; set; }

    public string? PolizaBenef2 { get; set; }

    public string? PolizaBenef2parentesco { get; set; }

    public string? PolizaBenef1 { get; set; }

    public string? PolizaBenef3 { get; set; }

    public string? PolizaBenef3parentesco { get; set; }

    public string? PolizaBenef4 { get; set; }

    public string? PolizaBenef4parentesco { get; set; }

    public string? CtaBancoOper { get; set; }

    public string? TipoSangreOper { get; set; }

    public string? ObservacionesOper { get; set; }

    public string? Cuenta { get; set; }

    public string? IdIngreso2 { get; set; }

    public string? Poblacion { get; set; }

    public string? IdIngreso { get; set; }

    public string? Subcta { get; set; }

    public string? Subclasifconta { get; set; }

    public string? Curp { get; set; }

    public string? Sexo { get; set; }

    public string? EstadoCivil { get; set; }

    public string? EstadoSalud { get; set; }

    public string? TipoContrato { get; set; }

    public string TipoEmpleado { get; set; } = null!;

    public string? CausaAlta { get; set; }

    public string? Estado { get; set; }

    public string? CausaBaja { get; set; }

    public decimal Salariodiariointegrado { get; set; }

    public string? TallaUniforme { get; set; }

    public int? TallaZapato { get; set; }

    public string? NoTarjetaLlave { get; set; }

    public string? Email { get; set; }

    public int? AlertaThermoTemp { get; set; }

    public int? AlertaThermoComb { get; set; }

    public int IdEstacion { get; set; }

    public decimal VecesSalarioMinimo { get; set; }

    public int? IdTarjetaOp { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdCompania { get; set; }

    public string? Observaciones { get; set; }
}
