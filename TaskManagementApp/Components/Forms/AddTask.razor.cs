using Microsoft.AspNetCore.Components;
using TaskManagementApp.Models;

namespace TaskManagementApp.Components.Forms
{
    public partial class AddTask
    {
        [SupplyParameterFromForm]
        public TaskEntity TaskEntity { get; set; } = new();

        [Parameter]
        public EventCallback OnTaskAdded { get; set; }

        public async Task CreateTask()
        {
            TaskEntity.IsCompleted = false;
            TaskEntity.CreatedAt = DateTime.Now;
            Database.TaskEntities.Add(TaskEntity);
            await Database.SaveChangesAsync();
            await OnTaskAdded.InvokeAsync();
        }
    }
}