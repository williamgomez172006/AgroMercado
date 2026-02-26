using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class AjustesInventario
{
    public int IdAjuste { get; set; }

    public int IdProducto { get; set; }

    public decimal? Cantidad { get; set; }

    public string? Motivo { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdEmpleado { get; set; }

    public virtual Empleado? IdEmpleadoNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
