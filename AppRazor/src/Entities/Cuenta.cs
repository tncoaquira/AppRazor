using AppRazor.src.Entities.Base;

namespace AppRazor.src.Entities

{
    public class Cuenta : Audit
    {
        public string? NroCuenta { get; set; }
        public string? Tipo { get; set; }
        public string? Nombre { get; set; }
        public decimal Saldo { get; set; }
        public string? Moneda { get; set; }
        public ICollection<Movimiento>? Movimientos { get; set; }

    }
}
