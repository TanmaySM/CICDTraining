namespace CICDTraining.API.Models
{
    public class MyTask
    {
        public Guid TaskId { get; set; } = Guid.NewGuid();
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(200)]
        public string TaskName { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public bool IsDone { get; set; }
    }
}
