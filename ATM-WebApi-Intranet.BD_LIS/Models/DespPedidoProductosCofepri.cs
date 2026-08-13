using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoProductosCofepri
{
    public int? IdPedido { get; set; }

    public int? Consecutivo { get; set; }

    public int? IdArea { get; set; }

    public int? IdProducto { get; set; }

    public int? SectorCofepris { get; set; }

    public string? NombreIngredienteActivo { get; set; }

    public string? NombreQuimico { get; set; }

    public string? DenominacionGenerica { get; set; }

    public string? DenominacionDistintiva { get; set; }

    public string? Fabricante { get; set; }

    public DateOnly? FechaCaducidad { get; set; }

    public string? LoteMedicamenteo { get; set; }

    public int? FormaFarmaceutica { get; set; }

    public int? CondicionesDeTransporte { get; set; }

    public string? NumeroCas { get; set; }

    public string? EmpresaImportadora { get; set; }

    public string? NoRegSanitaCicloplafest { get; set; }

    public string? DatosFabricante { get; set; }

    public string? DatosFormulador { get; set; }

    public string? DatosMaquilador { get; set; }

    public string? UsoAutorizado { get; set; }

    public string? RegSanita { get; set; }

    public string? PermisoImportacion { get; set; }

    public string? FolioImplVucem { get; set; }
}
