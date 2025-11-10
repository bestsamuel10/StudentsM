using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManageProtoType.Data;
using StudentManageProtoType.Models;

namespace StudentManageProtoType.Pages.Tasks
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public CreateModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public TaskItem Task { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            Task.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Task.IsCompleted = false;
            Task.DueDate = Task.DueDate?.ToUniversalTime();

            _db.Tasks.Add(Task);
            await _db.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}