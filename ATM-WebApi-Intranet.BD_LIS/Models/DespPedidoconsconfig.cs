using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoconsconfig
{
    public int IdPedidoconsconfig { get; set; }

    public string CveCliente { get; set; } = null!;

    public string CveRemitente { get; set; } = null!;

    public string CveDestinatario { get; set; } = null!;

    public int IdCliente { get; set; }

    public int IdRemitente { get; set; }

    public int IdDestinatario { get; set; }

    public int? IdConvenio { get; set; }

    public int? IdAreaconvenio { get; set; }

    public int IdAreaservicio { get; set; }

    public int Opcionfact { get; set; }

    public int IdTipoOperacion { get; set; }

    public int? IdResponsable { get; set; }

    public int? IdProducto { get; set; }

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;
}
