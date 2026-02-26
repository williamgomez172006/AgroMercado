using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Nit { get; set; }

    public string? Nrc { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
