namespace StudentManageProtoType.Controllers.Api
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using StudentManageProtoType.Models;
    using StudentManageProtoType.Services.Interfaces;
    using System.Threading.Tasks;

    [Route("api/tasks")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class TasksApiController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksApiController(ITaskService taskService) => _taskService = taskService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskItem model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _taskService.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskItem model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = await _taskService.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.DueDate = model.DueDate;
            existing.IsCompleted = model.IsCompleted;
            await _taskService.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _taskService.GetByIdAsync(id);
            if (existing == null) return NotFound();
            await _taskService.DeleteAsync(id);
            return NoContent();
        }
    }
}
