using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class Compra
{
    public int IdCompra { get; set; }

    public int IdProveedor { get; set; }

    public int IdEmpleado { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? TotalCompra { get; set; }

    public virtual ICollection<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;
}
