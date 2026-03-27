using AppRazor.Data;
using AppRazor.src.Entities;
using AppRazor.src.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppRazor.src.Repositories
{
    public class CuentaRepository : ICuentaRepository
    {
        private DataContext _context;

        public CuentaRepository(DataContext context)
        {
            _context = context;
        }
        public async Task Actualizar(Cuenta cuenta)
        {
            _context.Cuentas.Update(cuenta);
            await _context.SaveChangesAsync();
        }

        public async Task CrearCuenta(Cuenta cuenta)
        {
            await _context.Cuentas.AddAsync(cuenta);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Cuenta>, int)> ListarCuentas(int nroPagina, int limitePagina, string? filtro)
        {
            IQueryable<Cuenta> query = _context.Set<Cuenta>();
            if (filtro != null)
            {
                query = query.Where(w =>
                     w.NroCuenta.Contains(filtro) ||
                     w.Nombre.Contains(filtro));
            }
            var totalItems = await query.CountAsync();

            var items = await query
               .Skip((nroPagina - 1) * limitePagina)
               .Take(limitePagina).ToListAsync();

            return (items, totalItems);
        }

        public async Task<Cuenta> ObtenerCuenta(string nroCuenta)
        {
            return await _context.Cuentas.FirstOrDefaultAsync(m => m.NroCuenta == nroCuenta);
        }


    }
}
