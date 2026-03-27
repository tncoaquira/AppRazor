using AppRazor.Data;
using AppRazor.src.Entities;
using AppRazor.src.Repositories.Interface;
using AppRazor.src.Services.Interfaces;
using AppRazor.src.ViewModels;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AppRazor.src.Services
{
    public class MovimientoService : IMovimientoService
    {
        private DataContext _context;
        private IMovimientoRepository _repository;
        private readonly IMapper _mapper;

        public MovimientoService(DataContext context, IMovimientoRepository repository, IMapper mapper)
        {
            _context = context;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task CrearMovimiento(MovimientoModel movimiento)
        {
            var mapped = _mapper.Map<Movimiento>(movimiento);
            await _repository.CrearMovimiento(mapped);
        }

        public async Task<List<MovimientoModel>> ListarMovimientoPorNroCuenta(string nroCuenta)
        {
            var movimientos = await _context.Movimientos
                .Where(x => x.NroCuenta == nroCuenta)
                .OrderByDescending(x => x.Fecha)
                .Take(10)
                .ToListAsync();
            return _mapper.Map<List<MovimientoModel>>(movimientos);
        }

    }
}
