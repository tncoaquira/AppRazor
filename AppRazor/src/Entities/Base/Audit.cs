namespace AppRazor.src.Entities.Base
{
    public abstract class Audit
    {
        public bool Estado { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string? UsuarioModificacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

}
