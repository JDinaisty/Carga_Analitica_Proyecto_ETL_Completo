#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class Cliente
{
    public int ClienteId { get; set; }

    public string Nombre { get; set; }

    public string Apellido { get; set; }

    public string Email { get; set; }

    public string Telefono { get; set; }

    public string Ciudad { get; set; }

    public string Pais { get; set; }
}