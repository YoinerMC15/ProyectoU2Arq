using Microsoft.AspNetCore.Mvc;
using ProyectoU2.Domain.Entities;
using ProyectoU2.Domain.Interfaces;

namespace ProyectoU2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;

        public ProductosController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

      
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _productoRepository.GetAllAsync();
            return Ok(productos);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _productoRepository.GetByIdAsync(id);

            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            return Ok(producto);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _productoRepository.AddAsync(producto);
            await _productoRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
                return BadRequest(new { mensaje = "El ID no coincide" });

            var productoExistente = await _productoRepository.GetByIdAsync(id);

            if (productoExistente == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            productoExistente.Nombre = producto.Nombre;
            productoExistente.Descripcion = producto.Descripcion;
            productoExistente.Precio = producto.Precio;

            _productoRepository.Update(productoExistente);
            await _productoRepository.SaveChangesAsync();

            return Ok(productoExistente);
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _productoRepository.GetByIdAsync(id);

            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            _productoRepository.Delete(producto);
            await _productoRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
