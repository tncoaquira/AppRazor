using AppRazor.src.Common.Models;
using AppRazor.src.ViewModels;

namespace AppRazor.src.Services.Interfaces
{
    public interface IMovimientoService
    {
        Task CrearMovimiento(MovimientoModel movimiento);
        Task<List<MovimientoModel>> ListarMovimientoPorNroCuenta(string nroCuenta);
    }
}
