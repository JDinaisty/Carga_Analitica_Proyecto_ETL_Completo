using CargaAnalitica.Data.Context;
using CargaAnalitica.Data.Entities.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargaAnalitica.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DataExtractorController : ControllerBase
    {
        private readonly VentasOltpDBContext _db;
        private readonly ILogger<DataExtractorController> _logger;

        public DataExtractorController(VentasOltpDBContext db, ILogger<DataExtractorController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET: api/v1/DataExtractor/clientes
        [HttpGet("clientes")]
        public async Task<ActionResult<IEnumerable<ClienteApiDto>>> GetClientes(CancellationToken ct)
        {
            _logger.LogInformation("Recibida petición para extraer clientes.");

            var clientes = await _db.Clientes
                .AsNoTracking()
                .Select(c => new ClienteApiDto
                {
                    Id = c.ClienteId,
                    NombreCompleto = $"{c.Nombre} {c.Apellido}".Trim(),
                    Pais = c.Pais,
                    Ciudad = c.Ciudad,
                    Email = c.Email,
                    UltimaActualizacion = DateTime.UtcNow.ToString("O")
                })
                .ToListAsync(ct);

            if (!clientes.Any())
            {
                _logger.LogWarning("No se encontraron clientes en la base de datos OLTP.");
                return NotFound("No se encontraron clientes.");
            }

            return Ok(clientes);
        }

        // GET: api/v1/DataExtractor/productos
        [HttpGet("productos")]
        public async Task<ActionResult<IEnumerable<ProductoApiDto>>> GetProductos(CancellationToken ct)
        {
            _logger.LogInformation("Recibida petición para extraer productos.");

            var productos = await (from p in _db.Productos.AsNoTracking()
                                   join c in _db.Categorias.AsNoTracking()
                                   on p.CategoriaId equals c.CategoriaId into leftJoin
                                   from c in leftJoin.DefaultIfEmpty() // LEFT JOIN por seguridad
                                   select new ProductoApiDto
                                   {
                                       Id = p.ProductoId,
                                       Nombre = p.Nombre,
                                       Categoria = c != null ? c.NombreCategoria : "Sin Categoría",
                                       PrecioActual = p.PrecioBase,
                                       
                                       StockDisponible = p.StockActual
                                   })
                                   .ToListAsync(ct);

            if (!productos.Any())
            {
                _logger.LogWarning("No se encontraron productos en la base de datos OLTP.");
                return NotFound("No se encontraron productos.");
            }

            return Ok(productos);
        }
    }
}