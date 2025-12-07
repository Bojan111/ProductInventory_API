using Domain;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all products from database");
                return await _context.Products.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all products");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a single product by its ID.
        /// Returns null if not found.
        /// </summary>
        public async Task<Product?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching product with Id {ProductId}", id);
                return await _context.Products.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching product with Id {ProductId}", id);
                throw;
            }
        }

        /// <summary>
        /// Adds a new product to the database and saves changes.
        /// Returns the created product.
        /// </summary>
        public async Task<Product> CreateAsync(Product product)
        {
            try
            {
                _logger.LogInformation("Creating product {ProductName}", product.Name);
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating product {ProductName}", product.Name);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing product.
        /// Returns the updated product, or null if it does not exist.
        /// </summary>
        public async Task<Product?> UpdateAsync(Product product)
        {
            try
            {
                var existing = await _context.Products.FindAsync(product.Id);
                if (existing == null)
                {
                    _logger.LogWarning("Product with Id {ProductId} not found for update", product.Id);
                    return null;
                }

                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Quantity = product.Quantity;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Product with Id {ProductId} updated successfully", product.Id);
                return existing;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating product with Id {ProductId}", product.Id);
                throw;
            }
        }

        /// <summary>
        /// Deletes a product by ID.
        /// Returns true if deletion is successful, false if product not found.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning("Product with Id {ProductId} not found for deletion", id);
                    return false;
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Product with Id {ProductId} deleted successfully", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting product with Id {ProductId}", id);
                throw;
            }
        }
    }
}
