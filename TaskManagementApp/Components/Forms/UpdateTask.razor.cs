using Microsoft.AspNetCore.Components;
using TaskManagementApp.Models;

namespace TaskManagementApp.Components.Forms
{
    public partial class UpdateTask
    {
        [Parameter]
        public int Id { get; set; }

        [Parameter]
        public EventCallback OnTaskUpdated { get; set; }

        public TaskEntity TaskEntity { get; set; }

        protected override void OnParametersSet()
        {
            var entity = Database.TaskEntities.FirstOrDefault(t => t.Id == Id);

            if (entity != null)
            {
                TaskEntity = new TaskEntity
                {
                    Id = entity.Id,
                    Title = entity.Title,
                    Description = entity.Description,
                    IsCompleted = entity.IsCompleted,
                    CreatedAt = entity.CreatedAt
                };
            }
        }

        public async Task UpdateTaskEntity()
        {
            var entity = Database.TaskEntities.FirstOrDefault(t => t.Id == Id);
            if (entity != null)
            {
                entity.Title = TaskEntity.Title;
                entity.Description = TaskEntity.Description;
                entity.IsCompleted = TaskEntity.IsCompleted;
                await Database.SaveChangesAsync();
                await OnTaskUpdated.InvokeAsync();
            }
        }
    }
}