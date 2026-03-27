
using AppRazor.src.Entities;
using AppRazor.src.Repositories.Interface;
using AppRazor.src.Services.Interfaces;
using AppRazor.src.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppRazor.Pages.Cuentas
{
    public class IndexModel : PageModel
    {

        private readonly ICuentaService _cuentaService;
        private readonly ILogger<IndexModel> _logger;

        // Propiedades para la vista
        [BindProperty]
        public CuentaModel Cuenta { get; set; }
        public List<CuentaModel> Cuentas { get; set; } = new();
        public int Total { get; set; }
        public int Pagina { get; set; }
        public string Filtro { get; set; }
        public int LimitePagina { get; set; } = 10;

        public IndexModel(ICuentaService cuentaService, ILogger<IndexModel> logger)
        {
            _cuentaService = cuentaService;
            _logger = logger;
        }

        public async Task OnGetAsync(int? pagina, string? filtro)
        {
            try
            {
                Pagina = pagina ?? 1;
                var (items, total) = await _cuentaService.ListarCuentas(Pagina, LimitePagina, filtro);
                Cuentas = items;
                Total = total;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar cuentas");
                Cuentas = new List<CuentaModel>();
                TempData["ErrorMessage"] = "Error al cargar las cuentas";
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _cuentaService.CrearCuenta(Cuenta);
            return RedirectToPage("./Index");
        }
    }
}
