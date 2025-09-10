using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using To_Do.DTOs;
using To_Do.Models;

namespace To_Do.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CategoriesController(AppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var result = _db.categories.ToList();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var result = _db.categories.Find(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpPost]
        public IActionResult addCategory([FromBody] CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
            };
            _db.categories.Add(category);
            _db.SaveChanges();
            return Ok(category);
        }
        [HttpPut("{id}")]
        public IActionResult updatecat(int id, [FromBody] CategoryDto dto)
        {
            var result = _db.categories.Find(id);
            if (result == null) return NotFound();
            result.Name = dto.Name;
            _db.SaveChanges();
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public IActionResult deletecat(int id)
        {
            var result = _db.categories.Find(id);
            if (result == null) return NotFound();
            _db.Remove(result);
            _db.SaveChanges();
            return Ok(result);
        }
    }
}
