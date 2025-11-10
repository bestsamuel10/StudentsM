namespace StudentManageProtoType.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using StudentManageProtoType.Models;
    using StudentManageProtoType.Services.Interfaces;
    using System.Threading.Tasks;

    [Authorize]
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TaskController(ITaskService taskService, UserManager<ApplicationUser> userManager)
        {
            _taskService = taskService;
            _userManager = userManager;
        }

        // GET: /Task
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var all = await _taskService.GetAllAsync();
                return View(all);
            }
            var user = await _userManager.GetUserAsync(User);
            var tasks = await _taskService.GetByUserIdAsync(user.Id);
            return View(tasks);
        }

        // GET: /Task/Create
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            model.CreatedByUserId = user.Id;
            await _taskService.CreateAsync(model);
            TempData["Success"] = "Task created.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Task/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null) return NotFound();

            // Authorization: Members only allowed to edit their own
            if (!User.IsInRole("Admin"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (task.CreatedByUserId != user.Id) return Forbid();
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var existing = await _taskService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (existing.CreatedByUserId != user.Id) return Forbid();
            }

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.DueDate = model.DueDate;
            existing.IsCompleted = model.IsCompleted;

            await _taskService.UpdateAsync(existing);
            TempData["Success"] = "Task updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Task/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (task.CreatedByUserId != user.Id) return Forbid();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            await _taskService.DeleteAsync(id);
            TempData["Success"] = "Task deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
