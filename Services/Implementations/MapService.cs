using System.Net.Http.Headers; // Cần thêm để set User-Agent
using System.Text.Json;        // Cần thêm để xử lý JSON
using QLPhongTro.Services.Interfaces;

namespace QLPhongTro.Services.Implementations
{
    public class MapService : IMapService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public MapService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // Hàm phụ: Chuyển đổi Tên địa chỉ -> Tọa độ "Kinh độ,Vĩ độ"
        private async Task<string?> GetCoordinatesFromAddressAsync(string address)
        {
            try
            {
                // Sử dụng Nominatim API (Miễn phí)
                var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

                // QUAN TRỌNG: Nominatim yêu cầu phải có User-Agent header
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.UserAgent.ParseAdd("QLPhongTroApp/1.0"); // Đặt tên app tùy ý

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using (JsonDocument doc = JsonDocument.Parse(jsonString))
                    {
                        if (doc.RootElement.GetArrayLength() > 0)
                        {
                            var element = doc.RootElement[0];
                            string lat = element.GetProperty("lat").GetString() ?? "";
                            string lon = element.GetProperty("lon").GetString() ?? "";

                            // OSRM yêu cầu thứ tự: Kinh độ (Lon), Vĩ độ (Lat)
                            return $"{lon},{lat}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Geocoding Error: " + ex.Message);
            }
            return null;
        }

        public async Task<string> GetDirectionsAsync(string origin, string destination)
        {
            // BƯỚC 1: Lấy tọa độ của điểm đi và điểm đến
            var originCoords = await GetCoordinatesFromAddressAsync(origin);
            var destCoords = await GetCoordinatesFromAddressAsync(destination);

            // Nếu không tìm thấy tọa độ của 1 trong 2 nơi -> Trả về lỗi hoặc rỗng
            if (string.IsNullOrEmpty(originCoords) || string.IsNullOrEmpty(destCoords))
            {
                Console.WriteLine($"Không tìm thấy tọa độ cho: {origin} hoặc {destination}");
                return "{}";
            }

            // BƯỚC 2: Gọi OSRM với tọa độ vừa lấy được
            // Cấu trúc URL: {lon1},{lat1};{lon2},{lat2}
            var url = $"http://router.project-osrm.org/route/v1/driving/{originCoords};{destCoords}?overview=full&geometries=geojson";

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Map Service Error: " + ex.Message);
            }

            return "{}";
        }
    }
}