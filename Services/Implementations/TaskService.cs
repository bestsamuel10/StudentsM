using Microsoft.EntityFrameworkCore;
using StudentManageProtoType.Data;
using StudentManageProtoType.Models;
using StudentManageProtoType.Repositories.Interfaces;
using StudentManageProtoType.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManageProtoType.Services.Implementations
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly ApplicationDbContext _db;

        public TaskService(ITaskRepository repo, ApplicationDbContext db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            return await _repo.AddAsync(task);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return;
            await _repo.DeleteAsync(entity);
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            // Eager: repository uses Include()
            return await _repo.GetAllAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            // Example of Lazy Loading: if UseLazyLoadingProxies is enabled,
            // reading navigation property occurs when accessed (e.g., task.CreatedByUser)
            return await _repo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(string userId)
        {
            return await _repo.GetByUserIdAsync(userId);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            await _repo.UpdateAsync(task);
        }
    }
}