using System;

namespace QLPhongTro.Models.ViewModels
{
    public class BillViewModel
    {
        public int ContractId { get; set; }
        // Phòng
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public decimal Price { get; set; }
        public string Address { get; set; }
        public decimal Amount { get; set; }

        // Người thuê
        public string UserId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        // Hoá đơn
        public DateTime RentalDate { get; set; } = DateTime.Now;
        public string Note { get; set; }
    }
}
