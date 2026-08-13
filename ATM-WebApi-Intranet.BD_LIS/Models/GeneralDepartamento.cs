using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralDepartamento
{
    public int IdArea { get; set; }

    public int IdDepto { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Almacen { get; set; } = null!;

    public int IdCentroCostos { get; set; }

    public int? IdPeriodo { get; set; }

    public DateTime? FechaCierre { get; set; }

    public string Contable { get; set; } = null!;

    public bool? Encierre { get; set; }

    public int? IdSucursal { get; set; }

    public string? EsServicios { get; set; }

    public virtual ICollection<ContPolizaAlmacen> ContPolizaAlmacens { get; set; } = new List<ContPolizaAlmacen>();

    public virtual ICollection<CxpProveedorDepto> CxpProveedorDeptos { get; set; } = new List<CxpProveedorDepto>();

    public virtual ICollection<CxpRegistroEvalProveedorDet> CxpRegistroEvalProveedorDets { get; set; } = new List<CxpRegistroEvalProveedorDet>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ICollection<InventarioAjusteListum> InventarioAjusteLista { get; set; } = new List<InventarioAjusteListum>();

    public virtual ICollection<InventarioSalidasDir> InventarioSalidasDirs { get; set; } = new List<InventarioSalidasDir>();

    public virtual ICollection<InventarioTransferSol> InventarioTransferSolGeneralDepartamentoNavigations { get; set; } = new List<InventarioTransferSol>();

    public virtual ICollection<InventarioTransferSol> InventarioTransferSolGeneralDepartamentos { get; set; } = new List<InventarioTransferSol>();

    public virtual ICollection<MttoRepoper> MttoRepopers { get; set; } = new List<MttoRepoper>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<Usuario> IdUsuarios { get; set; } = new List<Usuario>();
}
