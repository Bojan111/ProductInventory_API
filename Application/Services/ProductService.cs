using Application.Interfaces;
using Domain;
using Infrastructure.Interfaces;

namespace Application.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Retrieves all products using the repository layer.
        /// </summary>
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

         /// <summary>
        /// Retrieves a product by ID using the repository layer.
        /// Returns null if product does not exist.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Creates a new product using the repository layer.
        /// Returns the created product with its ID.
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            return await _repository.CreateAsync(product);
        }

        /// <summary>
        /// Updates an existing product by ID.
        /// Returns the updated product, or null if product does not exist.
        /// </summary>
        public async Task<Product?> UpdateProductAsync(int id, Product product)
        {
            product.Id = id;
            return await _repository.UpdateAsync(product);
        }

        /// <summary>
        /// Deletes a product by ID.
        /// Returns true if deletion succeeded, false if product does not exist.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
