using AppRazor.src.Entities;
using AppRazor.src.ViewModels;

namespace AppRazor.src.Services.Interfaces
{
    public interface ICuentaService
    {
        Task CrearCuenta(CuentaModel cuenta);
        Task<(List<CuentaModel>, int total)> ListarCuentas(int nroPagina, int limitePagina, string? filtro);
        Task Actualizar(CuentaModel cuenta);
    }
}
