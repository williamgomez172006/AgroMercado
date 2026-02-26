using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public int NumeroCorrelativo { get; set; }

    public int IdVenta { get; set; }

    public int IdCliente { get; set; }

    public int IdTipoFactura { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? TotalFactura { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual TiposFactura IdTipoFacturaNavigation { get; set; } = null!;

    public virtual Venta IdVentaNavigation { get; set; } = null!;
}
