using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class TiposFactura
{
    public int IdTipoFactura { get; set; }

    public string NombreTipo { get; set; } = null!;

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
