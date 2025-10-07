using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using TodoApi.Data;
using TodoApi.Model;

namespace TodoApi.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskRepository _repo;

        public TasksController(TaskRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<TaskItem> Get(Guid id)
        {
            var item = _repo.GetById(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public IActionResult Create(TaskItem item)
        {
            if (item.Id == Guid.Empty)
                item.Id = Guid.NewGuid();

            bool created = _repo.Create(item);
            if (!created)
            {
                return BadRequest("Failed to create task. Check input data or try again.");
            }

            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, TaskItem item)
        {
            if (id != item.Id)
                return BadRequest("ID mismatch.");

            if (_repo.GetById(id) is null)
                return NotFound();

            bool updated = _repo.Update(item);
            if (!updated)
            {
                return BadRequest("Failed to update task. Check input data or try again.");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            if (_repo.GetById(id) is null)
                return NotFound();

            bool deleted = _repo.Delete(id);
            if (!deleted)
            {
                return StatusCode(500, "Failed to delete task.");
            }

            return NoContent();
        }
    }
}
