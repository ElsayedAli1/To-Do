using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using To_Do.DTOs;
using To_Do.Migrations;
using To_Do.Models;

namespace To_Do.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskItemsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TaskItemsController(AppDbContext db)
        {
            _db = db;
        }
        
        [HttpGet("My")]
        public async Task<IActionResult> GetMyTasks()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var myTasks = await _db.TaskItems
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return Ok(myTasks);
        }
        [HttpGet]
        public async Task<IActionResult> getall ()
        {
            var result = await _db.TaskItems.ToListAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> getbyId(int id)
        {
            var result = await _db.TaskItems.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("/categoryId{categoryId}")]
        public async Task<IActionResult> getbycategoryId(int categoryId)
        {
            var result = await _db.TaskItems.Where(x=>x.CategoryId==categoryId).ToListAsync();
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> getbyId([FromBody] AddTaskItemDto dto)
        {
            var task = new TaskItem
            {
                DateTime = dto.DateTime,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                Titel = dto.Titel,
                CategoryId = dto.CategoryId,
                
            };
            await _db.TaskItems.AddAsync(task);
            _db.SaveChanges();
            return Ok(task);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> updatetask(int id , [FromBody] AddTaskItemDto dto)
        {
            var result = await _db.TaskItems.FindAsync(id);
            if(result == null) 
                return NotFound();
            result.Description = dto.Description;
            result.IsCompleted = dto.IsCompleted;
            result.Titel = dto.Titel;
            result.DateTime = dto.DateTime;
            result.CategoryId = dto.CategoryId;
            _db.SaveChanges();
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveTask(int id)
        {
            var result = await _db.TaskItems.FindAsync(id);
            if (result == null) return NotFound("this task is not found");
            _db.Remove(result);
            _db.SaveChanges() ;
            return Ok(result);
        }
    }
}
