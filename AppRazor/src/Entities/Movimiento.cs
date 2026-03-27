using AppRazor.src.Entities.Base;

namespace AppRazor.src.Entities
{
    public class Movimiento : Audit
    {
        public string NroCuenta { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } = null!;
        public decimal Importe { get; set; }
        public Cuenta Cuenta { get; set; } = null!;
    }
}
