#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class DimCliente
{
    public int ClienteKey { get; set; }

    public string IdClienteOrigen { get; set; }

    public string Nombre { get; set; }

    public string Email { get; set; }

    public string Pais { get; set; }

    public string Ciudad { get; set; }

    public string TipoCliente { get; set; }

    public int FuenteKey { get; set; }
}