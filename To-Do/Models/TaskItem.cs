namespace To_Do.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Titel { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DateTime { get; set; }= DateTime.UtcNow;
       
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string UserId { get; set; }              
        public AppUser User { get; set; }               



    }
}
