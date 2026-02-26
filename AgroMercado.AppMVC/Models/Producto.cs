using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public int IdCategoria { get; set; }

    public int IdUnidad { get; set; }

    public decimal PrecioBase { get; set; }

    public decimal? StockActual { get; set; }

    public decimal? StockMinimo { get; set; }

    public bool? Estado { get; set; }

    public virtual ICollection<AjustesInventario> AjustesInventarios { get; set; } = new List<AjustesInventario>();

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual UnidadesMedidum IdUnidadNavigation { get; set; } = null!;
}
