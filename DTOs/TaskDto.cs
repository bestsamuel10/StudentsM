using System;

namespace StudentManageProtoType.DTOs
{
    public record TaskDto(int Id, string Title, string? Description, DateTime? DueDate, bool IsCompleted, string CreatedByUserId);
}
