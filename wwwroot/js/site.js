
// Biến toàn cục map
var map;
var routingControl;

$(document).ready(function () {
    // 1. Alert tự tắt
    window.setTimeout(function () {
        $(".alert").fadeTo(500, 0).slideUp(500, function () {
            $(this).remove();
        });
    }, 5000);

    // 2. Khởi tạo map nếu có thẻ div id="map"
    if (document.getElementById('map')) {
        initSimpleMap();
    }
});

// Hàm khởi tạo bản đồ đơn giản
function initSimpleMap() {
    // Mặc định TP.HCM
    var defaultLat = 10.7769;
    var defaultLng = 106.7009;

    map = L.map('map').setView([defaultLat, defaultLng], 13);

    //  Sử dụng OpenStreetMap Tile chuẩn 
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '© OpenStreetMap contributors'
    }).addTo(map);
}

// Hàm tính toán đường đi (Gọi từ nút "Xem lộ trình")
function calculateRoute() {
    var startInput = document.getElementById('originInput').value;
    var destLat = document.getElementById('destLat').value;
    var destLng = document.getElementById('destLng').value;

    if (!destLat || !destLng || destLat == 0) {
        alert("Vui lòng chọn một phòng trọ trước!");
        return;
    }

    if (!startInput) {
        alert("Vui lòng nhập điểm xuất phát!");
        return;
    }

    // Ở đây dùng geocoding đơn giản của Nominatim để tìm tọa độ điểm đi 
    var url = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(startInput)}`;

    $.getJSON(url, function(data) {
        if (data && data.length > 0) {
            var startLat = data[0].lat;
            var startLng = data[0].lon;

            // Xóa đường cũ nếu có
            if (routingControl) {
                map.removeControl(routingControl);
            }

            // Vẽ đường mới dùng OSRM
            routingControl = L.Routing.control({
                waypoints: [
                    L.latLng(startLat, startLng),
                    L.latLng(destLat, destLng)
                ],
                language: 'vi',
                routeWhileDragging: true,
                showAlternatives: true,
                lineOptions: {
                    styles: [{color: 'blue', opacity: 0.6, weight: 5}]
                }
            }).addTo(map);
            
            document.getElementById('routeInfo').innerHTML = "<span class='text-success'>Đã tìm thấy đường đi!</span>";
        } else {
            alert("Không tìm thấy địa điểm xuất phát. Hãy thử địa chỉ cụ thể hơn.");
        }
    });
}