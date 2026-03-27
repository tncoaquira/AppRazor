namespace AppRazor.src.ViewModels
{
    public class MovimientoModel
    {
        public string NroCuenta { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } = null!;
        public decimal Importe { get; set; }
    }
}
