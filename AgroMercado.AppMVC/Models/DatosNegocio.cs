using System;
using System.Collections.Generic;

namespace AgroMercado.AppMVC.Models;

public partial class DatosNegocio
{
    public int IdNegocio { get; set; }

    public string? Nombre { get; set; }

    public string? Direccion { get; set; }

    public string? Nit { get; set; }

    public string? Nrc { get; set; }

    public string? Telefono { get; set; }
}
