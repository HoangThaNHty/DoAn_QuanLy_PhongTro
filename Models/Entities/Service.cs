using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLPhongTro.Models.Entities
{
    public class Service
    {
        [Key]
        public int ServiceID { get; set; }


        [Required(ErrorMessage = "Tên dịch vụ không được để trống")]
        [StringLength(100)]
        public string ServiceName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitPrice { get; set; }

        [StringLength(50)]
        public string? UnitType { get; set; }


        // Quan hệ nhiều-nhiều với Room
        public virtual ICollection<Room> Rooms { get; set; }
    }
}