using AppRazor.src.Common.Models;
using AppRazor.src.Entities;

namespace AppRazor.src.Repositories.Interface
{
    public interface ICuentaRepository
    {
        Task CrearCuenta(Cuenta cuenta);
        Task<(List<Cuenta>, int total)> ListarCuentas(int nroPagina, int limitePagina, string? filtro);
        Task<Cuenta> ObtenerCuenta(string nroCuenta);
        Task Actualizar(Cuenta cuenta);
    }
}
