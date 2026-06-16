namespace GymManagement.Models
{
    public class Plan
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; }= default!;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public bool IsActiv { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
