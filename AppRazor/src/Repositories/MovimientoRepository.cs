using AppRazor.Data;
using AppRazor.src.Entities;
using AppRazor.src.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppRazor.src.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private DataContext _context;

        public MovimientoRepository(DataContext context)
        {
            _context = context;
        }

        public async Task CrearMovimiento(Movimiento movimiento)
        {
            await _context.Movimientos.AddAsync(movimiento);
        }

        public async Task<IEnumerable<Movimiento>> ListarMovimientoPorNroCuenta(string nroCuenta)
        {
            return await _context.Movimientos
                .Where(x => x.NroCuenta == nroCuenta)
                .OrderByDescending(x => x.Fecha)
                .Take(10)
                .ToListAsync();
        }

    }
}
