using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Domain;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        { 
           return Ok(await _service.GetAllProductsAsync());
        } 

        /// <summary>
        /// Retrieves a single product by its ID.
        /// Returns 404 if the product is not found.
        /// </summary>

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetProductByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }

        /// <summary>
        /// Creates a new product in the database.
        /// Returns the created product with its generated ID.
        /// </summary>

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var created = await _service.CreateProductAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing product identified by its ID.
        /// Returns 404 if the product does not exist.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            var updated = await _service.UpdateProductAsync(id, product);
            return updated != null ? Ok(updated) : NotFound();
        }

        /// <summary>
        /// Deletes a product by its ID.
        /// Returns 204 if deletion is successful, 404 if product not found.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteProductAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
