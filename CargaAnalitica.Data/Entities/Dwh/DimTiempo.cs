#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class DimTiempo
{
    public int DateKey { get; set; }

    public DateOnly Fecha { get; set; }

    public int DiaNumeroMes { get; set; }

    public int DiaNumeroAnio { get; set; }

    public string DiaNombreSemana { get; set; }

    public int MesNumero { get; set; }

    public string MesNombre { get; set; }

    public int CalendarioTrimestre { get; set; }

    public int CalendarioSemestre { get; set; }

    public int CalendarioAnio { get; set; }

    public int FiscalTrimestre { get; set; }

    public int FiscalSemestre { get; set; }

    public int FiscalAnio { get; set; }
}