using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Models
{
    public class TaskEntity
    {
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}