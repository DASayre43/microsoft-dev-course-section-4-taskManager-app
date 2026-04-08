using System.ComponentModel.DataAnnotations;
namespace TaskManagerApp.Models
{
    public class TaskItem
    {
        public int order { get; set; } = 0;
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required(ErrorMessage = "Task name is required")]
        public string Name { get; set; } = "";

        public string Color { get; set; } = "#ffffff";
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}