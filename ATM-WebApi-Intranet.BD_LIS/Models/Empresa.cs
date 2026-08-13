using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Empresa
{
    public int IdClienteEmisor { get; set; }

    public string Rfc { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Calle { get; set; } = null!;

    public string? NoExt { get; set; }

    public string? NoInt { get; set; }

    public string Colonia { get; set; } = null!;

    public string Localidad { get; set; } = null!;

    public string Referencia { get; set; } = null!;

    public string Municipio { get; set; } = null!;

    public string Edo { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public string Cp { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Ri { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int IdCompania { get; set; }

    public string? RegimenFiscal { get; set; }

    public string RegistroPatronal { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public int? IdEmpresaRoutech { get; set; }

    public string TipoContribuyente { get; set; } = null!;

    public string Curp { get; set; } = null!;

    public int IdRegimenfiscal { get; set; }

    public int IdRazon { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public decimal FactorImss { get; set; }

    public decimal TopesueldoImss { get; set; }

    public decimal FctorexcedImss { get; set; }

    public int IdPais { get; set; }

    public string? Sociedad { get; set; }

    public int IdTipoPermiso { get; set; }

    public string NumPermisoSct { get; set; } = null!;

    public string? Logo { get; set; }

    public string? IdTipoEmpresa { get; set; }

    public int? IdCliente { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdCoordinadora { get; set; }

    public string? TipoAreaFact { get; set; }

    public int? IdAreaFactura { get; set; }

    public string? TipoAreaRecep { get; set; }

    public int? IdAreaRecepcion { get; set; }

    public decimal? AumentoMo { get; set; }

    public decimal? AumentoRef { get; set; }

    public decimal? AumentoOste { get; set; }

    public decimal? AumentoSalD { get; set; }

    public decimal? AumentoComb { get; set; }

    public decimal? AumentoTransf { get; set; }

    public decimal? AumentoRepP { get; set; }

    public string? FacAtrAdquirente { get; set; }

    public string? FacAtrAdquirente1 { get; set; }

    public int? IdConceptoFact { get; set; }

    public decimal? PorcentajeGananciaFact { get; set; }

    public int? AreaRecepcionOtrosGastos { get; set; }

    public string? LogoEmpresa { get; set; }

    public int IdLogo { get; set; }

    public int WidthLogo { get; set; }

    public int HeightLogo { get; set; }

    public int? FacilidadesAdminEstatus { get; set; }

    public virtual ICollection<ContConfigReporte> ContConfigReportes { get; set; } = new List<ContConfigReporte>();

    public virtual ICollection<ContCuentaEmpresa> ContCuentaEmpresas { get; set; } = new List<ContCuentaEmpresa>();

    public virtual ICollection<ContEjercicio> ContEjercicios { get; set; } = new List<ContEjercicio>();

    public virtual ICollection<ContPresupuesto> ContPresupuestos { get; set; } = new List<ContPresupuesto>();

    public virtual ICollection<ContPresupuestosCentrocosto> ContPresupuestosCentrocostos { get; set; } = new List<ContPresupuestosCentrocosto>();

    public virtual ICollection<ContSucursal> ContSucursals { get; set; } = new List<ContSucursal>();

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual EmpresaRegimenFiscal IdRegimenfiscalNavigation { get; set; } = null!;
}
