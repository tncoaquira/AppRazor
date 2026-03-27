using System.Collections.Generic;
using AppRazor.src.Common.Models;
using AppRazor.Data;
using AppRazor.src.Entities;
using AppRazor.src.Repositories.Interface;
using AppRazor.src.Services.Interfaces;
using AppRazor.src.ViewModels;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AppRazor.src.Services
{
    public class CuentaService : ICuentaService
    {
        private DataContext _context;
        private ICuentaRepository _repository;
        private readonly IMapper _mapper;

        public CuentaService(DataContext context, ICuentaRepository repository, IMapper mapper)
        {
            _context = context;
            _repository = repository;
            _mapper = mapper;
        }
        public async Task Actualizar(CuentaModel cuenta)
        {
            var mapped = _mapper.Map<Cuenta>(cuenta);
            await _repository.Actualizar(mapped);
            await _context.SaveChangesAsync();
        }

        public async Task CrearCuenta(CuentaModel cuenta)
        {
            var mapped = _mapper.Map<Cuenta>(cuenta);
            await _repository.CrearCuenta(mapped);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<CuentaModel>, int)> ListarCuentas(int nroPagina, int limitePagina, string? filtro)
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

            var mapped = _mapper.Map<List<CuentaModel>>(items);
            return (mapped, totalItems);
        }



    }
}
