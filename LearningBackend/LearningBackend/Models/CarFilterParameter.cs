namespace LearningBackend.Models
{
    public class CarFilterParameter
    {
        public string? Colour { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
