using Moq;
using StudentManageProtoType.Models;
using StudentManageProtoType.Repositories.Interfaces;
using StudentManageProtoType.Services.Implementations;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManageProtoType.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task GetByUserIdAsync_Returns_Tasks_For_User()
        {
            // Arrange
            var mockRepo = new Mock<ITaskRepository>();
            var fakeTasks = new List<TaskItem> {
                new TaskItem { Id = 1, Title = "T1", CreatedByUserId = "user1" },
                new TaskItem { Id = 2, Title = "T2", CreatedByUserId = "user1" }
            };
            mockRepo.Setup(r => r.GetByUserIdAsync("user1"))
                .ReturnsAsync(fakeTasks);

            var service = new TaskService(mockRepo.Object, null!);

            // Act
            var result = await service.GetByUserIdAsync("user1");

            // Assert
            Assert.NotNull(result);
            Assert.Collection(result, t => Assert.Equal(1, t.Id), t => Assert.Equal(2, t.Id));
        }
    }
}
