namespace To_Do.DTOs
{
    public class AddTaskItemDto
    {
        public string Titel { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public int CategoryId { get; set; }
    }
}
