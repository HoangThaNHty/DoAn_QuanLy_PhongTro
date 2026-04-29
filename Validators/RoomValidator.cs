using QLPhongTro.Models.ViewModels.Rooms;

namespace QLPhongTro.Validators
{
    public static class RoomValidator
    {
        public static Dictionary<string, string> Validate(CreateRoomViewModel model)
        {
            var errors = new Dictionary<string, string>();

            if (model.BasePrice < 0)
                errors.Add("BasePrice", "Giá phòng không được là số âm.");

            if (model.Area <= 0)
                errors.Add("Area", "Diện tích phải lớn hơn 0.");

            if (string.IsNullOrEmpty(model.Address) || model.Address.Length < 10)
                errors.Add("Address", "Địa chỉ phải chi tiết hơn (tối thiểu 10 ký tự).");

            return errors;
        }
    }
}