using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class UnidadesMedidum
{
    public int IdUnidad { get; set; }

    public string NombreUnidad { get; set; } = null!;

    public string? Abreviatura { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
