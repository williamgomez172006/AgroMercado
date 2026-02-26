using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class Venta
{
    public int IdVenta { get; set; }

    public int IdEmpleado { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? TotalVenta { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
