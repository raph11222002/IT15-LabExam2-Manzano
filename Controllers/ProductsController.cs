using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductInventoryApi.Data;
using ProductInventoryApi.Models;

namespace ProductInventoryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            product.ProductId = 0;
            product.DateCreated = DateTime.Now;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product updatedProduct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            product.ProductName = updatedProduct.ProductName;
            product.Category = updatedProduct.Category;
            product.Price = updatedProduct.Price;
            product.StockQuantity = updatedProduct.StockQuantity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Product updated successfully.",
                product
            });
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Product deleted successfully." });
        }

        // POST: api/products/5/add-stock
        [HttpPost("{id}/add-stock")]
        public async Task<IActionResult> AddStock(int id, [FromBody] StockRequest request)
        {
            if (request == null || request.Quantity <= 0)
                return BadRequest(new { message = "Quantity must be greater than zero." });

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            product.StockQuantity += request.Quantity;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stock added successfully.",
                product.ProductId,
                product.ProductName,
                product.StockQuantity
            });
        }

        // POST: api/products/5/sell
        [HttpPost("{id}/sell")]
        public async Task<IActionResult> SellStock(int id, [FromBody] StockRequest request)
        {
            if (request == null || request.Quantity <= 0)
                return BadRequest(new { message = "Quantity must be greater than zero." });

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            if (product.StockQuantity < request.Quantity)
            {
                return BadRequest(new
                {
                    message = "Insufficient stock.",
                    availableStock = product.StockQuantity,
                    requestedQuantity = request.Quantity
                });
            }

            product.StockQuantity -= request.Quantity;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stock sold successfully.",
                product.ProductId,
                product.ProductName,
                product.StockQuantity
            });
        }
    }
}