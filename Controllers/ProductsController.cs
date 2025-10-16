using Microsoft.AspNetCore.Mvc;
using Lab7.Models;

namespace Lab7.Controllers
{
    public class ProductsController : ControllerBase
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "iPhone 15", Price = 25000000, Description = "Điện thoại thông minh", Category = "Điện thoại" },
            new Product { Id = 2, Name = "MacBook Pro", Price = 45000000, Description = "Laptop cao cấp", Category = "Laptop" },
            new Product { Id = 3, Name = "Samsung Galaxy S24", Price = 22000000, Description = "Điện thoại Android", Category = "Điện thoại" }
        };
        private static int _nextId = 4;

        // Conventional routing: GET /products
        public IActionResult Index()
        {
            return Ok(_products);
        }

        // Conventional routing: GET /products/{id}
        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        // Attribute routing: GET /api/products/search?name={keyword}
        [HttpGet]
        [Route("api/products/search")]
        public IActionResult Search([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Từ khóa tìm kiếm không được để trống");

            var results = _products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(results);
        }

        // Attribute routing: POST /api/products
        [HttpPost]
        [Route("api/products")]
        public IActionResult Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            product.Id = _nextId++;
            product.CreatedDate = DateTime.Now;
            _products.Add(product);
            return CreatedAtAction(nameof(Details), new { id = product.Id }, product);
        }

        // Attribute routing: PUT /api/products/{id}
        [HttpPut]
        [Route("api/products/{id}")]
        public IActionResult Update(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
                return NotFound();

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
            existingProduct.Category = product.Category;

            return NoContent();
        }

        // Attribute routing: DELETE /api/products/{id}
        [HttpDelete]
        [Route("api/products/{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            _products.Remove(product);
            return NoContent();
        }
    }
}
