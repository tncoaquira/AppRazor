using AppRazor.src.Entities;

namespace AppRazor.src.Repositories.Interface
{
    public interface IMovimientoRepository
    {
        Task CrearMovimiento(Movimiento movimiento);
        Task<IEnumerable<Movimiento>> ListarMovimientoPorNroCuenta(string nroCuenta);
    }
}
