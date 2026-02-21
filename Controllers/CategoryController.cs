using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WepApiFirstProject.Context;
using WepApiFirstProject.DTOs;
using WepApiFirstProject.Entities;

namespace WepApiFirstProject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly YeniMarketDbContext _context;

        public CategoryController(YeniMarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        //[Route("GetAll")] //1 ci şekilde yazılabilir
        //[Route("[action]")] // 2 ci şekilde yazılabilir
        public IActionResult GetAll()
        {
            var Categories = _context.Categories.ToList();
            return Ok(Categories);
        }
        [HttpPost]
        public IActionResult Create(CreateCategoryDto category)
        {
            //var newCategory = new Category
            //{
            //    Name = category.Name,
            //    Description = category.Description
            //};
            Category newCategory = new Category
            {
                Name = category.Name,
                Description = category.Description
            };
            _context.Categories.Add(newCategory);
            _context.SaveChanges();
            return Ok("Category added successfully");

        }
        //[HttpPut]
        //public IActionResult Update(int id,Category category)
        //{
        //    var existingCategory = _context.Categories.FirstOrDefault(c => c.Id == id);
        //    if (existingCategory == null)
        //    {
        //        return NotFound("Category not found");
        //    }
        //    existingCategory.Id = category.Id;
        //    existingCategory.Name = category.Name;
        //    existingCategory.Description = category.Description;
        //    _context.Categories.Update(existingCategory);
        //    _context.SaveChanges();
        //    return Ok("Category updated successfully");

        //}
        [HttpPut]
        public IActionResult Update(UpdateCategoryDto updateCategory)
        {
            var existingCategory = _context.Categories.FirstOrDefault(c => c.Id == updateCategory.OldId);
            if (existingCategory == null)
            {
                return NotFound("Category not found");
            }
            var Category = new Category
            {
                Name = updateCategory.Name,
                Description = updateCategory.Description
            };
            _context.Categories.Update(Category);
            _context.SaveChanges();
            return Ok("Category updated successfully");

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound("Category not found");
            }
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return Ok("Category deleted successfully");
        }
        [HttpGet]
        [Route("{id}")] // api/category/5
        public IActionResult GetById(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound("Category not found");
            }
            return Ok(category);
        }
    }
}
