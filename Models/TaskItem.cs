using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManageProtoType.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = null!;

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        [Required]
        public string CreatedByUserId { get; set; } = null!;

        // For lazy loading set virtual (and enabled in DbContext with UseLazyLoadingProxies)
        public virtual ApplicationUser? CreatedByUser { get; set; }
    }
}
