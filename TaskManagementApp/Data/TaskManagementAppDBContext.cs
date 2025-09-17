using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Models;

namespace TaskManagementApp.Data
{
    public class TaskManagementAppDBContext : DbContext
    {
        public TaskManagementAppDBContext(DbContextOptions<TaskManagementAppDBContext> options)
            : base(options)
        {
        }

        public DbSet<TaskEntity> TaskEntities { get; set; } = null;
    }
}