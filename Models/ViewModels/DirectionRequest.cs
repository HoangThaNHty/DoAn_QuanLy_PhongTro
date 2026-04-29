namespace QLPhongTro.Models.ViewModels
{
    public class DirectionRequest
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string TravelMode { get; set; } = "DRIVING";
    }
}