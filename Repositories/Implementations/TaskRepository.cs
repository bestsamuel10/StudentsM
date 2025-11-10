using Microsoft.EntityFrameworkCore;
using StudentManageProtoType.Data;
using StudentManageProtoType.Models;
using StudentManageProtoType.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManageProtoType.Repositories.Implementations
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _db;
        public TaskRepository(ApplicationDbContext db) => _db = db;

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _db.Set<TaskItem>().Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(TaskItem task)
        {
            _db.Set<TaskItem>().Remove(task);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            // Eager loading example:
            return await _db.Set<TaskItem>()
                .Include(t => t.CreatedByUser)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _db.Set<TaskItem>()
                .Include(t => t.CreatedByUser) // eager
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(string userId)
        {
            return await _db.Set<TaskItem>()
                .Where(t => t.CreatedByUserId == userId)
                .ToListAsync();
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _db.Set<TaskItem>().Update(task);
            await _db.SaveChangesAsync();
        }
    }
}
