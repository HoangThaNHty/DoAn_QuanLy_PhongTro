namespace QLPhongTro.Models.ViewModels
{
    public class RoomSearchViewModel
    {
        public string Keyword { get; set; }
        public string District { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public double? MinArea { get; set; }
    }
}
