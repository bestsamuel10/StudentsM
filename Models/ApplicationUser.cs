using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace StudentManageProtoType.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation
        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
