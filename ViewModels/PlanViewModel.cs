namespace GymManagement.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public string PlanType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
