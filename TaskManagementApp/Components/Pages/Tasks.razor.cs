using TaskManagementApp.Models;

namespace TaskManagementApp.Components.Pages
{
    public partial class Tasks
    {
        private List<TaskEntity> tasks = new List<TaskEntity>();
        private Modal modal = default!;
        private string title = string.Empty;
        private int taskId = 0;
        private string text = string.Empty;
        private bool? taskStatus = null;
        private string taskOrder = string.Empty;

        protected override void OnInitialized()
        {
            tasks = Database.TaskEntities.ToList();
        }

        private void ShowAddTaskForm()
        {
            title = "Add Task";
            modal.Show();
        }

        private void ShowEditTaskForm(int Id)
        {
            title = "Update Task";
            taskId = Id;
            modal.Show();
        }

        private void DeleteTask(int Id)
        {
            var taskEntity = Database.TaskEntities.FirstOrDefault(t => t.Id == Id);

            Database.TaskEntities.Remove(taskEntity);
            Database.SaveChanges();
            tasks = Database.TaskEntities.ToList();
        }

        private void ChangeStatus(int Id)
        {
            var taskEntity = Database.TaskEntities.FirstOrDefault(t => t.Id == Id);

            if (taskEntity.IsCompleted == false)
            {
                taskEntity.IsCompleted = true;
            }
            else if (taskEntity.IsCompleted == true)
            {
                taskEntity.IsCompleted = false;
            }

            Database.TaskEntities.Update(taskEntity);
            Database.SaveChanges();
            tasks = Database.TaskEntities.ToList();
        }

        private void OnTaskFormSubmitted()
        {
            tasks = Database.TaskEntities.ToList();
            modal.Close();
        }

        private void OnStatusSelected(bool? status)
        {
            taskStatus = status;
        }

        private async Task Search()
        {
            tasks = Database.TaskEntities.ToList();

            if (text != string.Empty)
            {
                tasks = tasks.FindAll(x => x.Title.Contains(text));
            }

            if (taskStatus != null)
            {
                tasks = tasks.FindAll(x => x.IsCompleted == taskStatus);
            }

            if (taskOrder == "Desc")
            {
                tasks = tasks.OrderByDescending(x => x.CreatedAt).ToList();
            }
            else
            {
                tasks = tasks.OrderBy(x => x.CreatedAt).ToList();
            }
        }
    }
}