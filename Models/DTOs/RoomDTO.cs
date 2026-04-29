namespace QLPhongTro.Models.DTOs
{
    public class RoomDTO
    {
        public int RoomID { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public string ThumbnailUrl { get; set; }
        public double? Area { get; set; }
    }
}