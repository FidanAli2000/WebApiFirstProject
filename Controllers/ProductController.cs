using Microsoft.AspNetCore.Mvc;
using WepApiFirstProject.Context;
using WepApiFirstProject.DTOs;
using WepApiFirstProject.Entities;

namespace WepApiFirstProject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly YeniMarketDbContext _context;

        public ProductController(YeniMarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        [HttpPost]
        public IActionResult Create(CreateProductDto productDto)
        {
            Product newProduct = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId
            };

            _context.Products.Add(newProduct);
            _context.SaveChanges();
            return Ok("Product added successfully");
        }

        [HttpPut]
        public IActionResult Update(UpdateProductDto updateProduct)
        {
            var existingProduct = _context.Products.FirstOrDefault(p => p.Id == updateProduct.Id);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            existingProduct.Name = updateProduct.Name;
            existingProduct.Price = updateProduct.Price;
            existingProduct.CategoryId = updateProduct.CategoryId;

            _context.Products.Update(existingProduct);
            _context.SaveChanges();
            return Ok("Product updated successfully");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            return Ok("Product deleted successfully");
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound("Product not found");
            }
            return Ok(product);
        }
    }
}