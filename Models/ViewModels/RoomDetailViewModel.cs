namespace QLPhongTro.Models.ViewModels.Rooms
{
    public class RoomDetailViewModel
    {
        public QLPhongTro.Models.Entities.Room Room { get; set; }
        public List<QLPhongTro.Models.Entities.Room> RelatedRooms { get; set; }
        public bool IsFavorite { get; set; }
    }
}
