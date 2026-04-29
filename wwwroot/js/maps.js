let map;
let markers = [];
let routingControl; 

function initMap() {
    // Khởi tạo bản đồ (Mặc định Hà Nội)
    // Sử dụng Leaflet (L) thay vì google.maps
    const defaultLocation = [21.0285, 105.8542]; // Leaflet dùng mảng [lat, lng]

    // Khởi tạo map tại div id="map"
    map = L.map('map').setView(defaultLocation, 13);

    // Thêm lớp gạch nền (Tile Layer) từ OpenStreetMap (Miễn phí)
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors',
        maxZoom: 19
    }).addTo(map);

    //  Vẽ các marker từ dữ liệu `roomsData`
    if (typeof roomsData !== 'undefined' && roomsData.length > 0) {
        loadMarkers(roomsData);
    }
}

function loadMarkers(rooms) {
    // Tạo custom icon cho đẹp (Optional)
    var redIcon = new L.Icon({
        iconUrl: 'https://raw.githubusercontent.com/pointhi/leaflet-color-markers/master/img/marker-icon-2x-red.png',
        shadowUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/0.7.7/images/marker-shadow.png',
        iconSize: [25, 41],
        iconAnchor: [12, 41],
        popupAnchor: [1, -34],
        shadowSize: [41, 41]
    });

    rooms.forEach(room => {
        // Kiểm tra xem phòng có tọa độ không
        // Logic thực tế: Nếu user nhập địa chỉ mà chưa có tọa độ, ta phải geocode (chuyển đổi)
        // Nhưng Leaflet không có Geocoder sẵn ngon như Google. 
        // Ta ưu tiên dùng Lat/Long đã lưu trong DB.
        
        let lat = room.latitude || 21.0285;
        let lng = room.longitude || 105.8542;

        // Nếu dữ liệu có tọa độ hợp lệ
        if (room.latitude && room.longitude) {
            const marker = L.marker([lat, lng], {icon: redIcon}).addTo(map);
            
            const popupContent = `
                <div style="width:200px">
                    <b>${room.title}</b><br/>
                    <span style="color:red; font-weight:bold">${new Intl.NumberFormat().format(room.price)} đ</span><br/>
                    <small>${room.address}</small><br/>
                    <a href="/Room/Details/${room.id}" class="btn btn-sm btn-primary mt-1">Xem chi tiết</a>
                </div>
            `;

            marker.bindPopup(popupContent);

            marker.on('click', () => {
                selectRoom(room.address, room.id, lat, lng);
            });

            markers.push(marker);
        }
    });
}

// Hàm chọn phòng để chỉ đường
function selectRoom(address, id, lat, lng) {
    document.getElementById("destinationInput").value = address;
    // Lưu tọa độ đích vào attribute để dùng tính đường
    document.getElementById("destinationInput").setAttribute("data-lat", lat);
    document.getElementById("destinationInput").setAttribute("data-lng", lng);
}

// Hàm tính toán đường đi (Dùng OSRM public API qua plugin Leaflet Routing Machine)
function calculateRoute() {
    const outputDiv = document.getElementById("routeInfo");
    const destInput = document.getElementById("destinationInput");
    
    // Lấy tọa độ đích
    const destLat = destInput.getAttribute("data-lat");
    const destLng = destInput.getAttribute("data-lng");

    if (!destLat || !destLng) {
        alert("Vui lòng chọn một phòng trọ trên bản đồ!");
        return;
    }

    outputDiv.innerHTML = "<i class='fa fa-spinner fa-spin'></i> Đang tìm vị trí của bạn...";

    // Lấy vị trí hiện tại của người dùng
    map.locate({setView: true, maxZoom: 16});

    map.on('locationfound', function(e) {
        const userLat = e.latlng.lat;
        const userLng = e.latlng.lng;

        outputDiv.innerHTML = "Đang tính toán tuyến đường...";

        // Xóa đường cũ nếu có
        if (routingControl) {
            map.removeControl(routingControl);
        }

        // Vẽ đường đi mới dùng Leaflet Routing Machine 
        if (typeof L.Routing !== 'undefined') {
            routingControl = L.Routing.control({
                waypoints: [
                    L.latLng(userLat, userLng),
                    L.latLng(destLat, destLng)
                ],
                routeWhileDragging: false,
                language: 'vi', // Tiếng Việt
                createMarker: function() { return null; } 
            }).on('routesfound', function(e) {
                var routes = e.routes;
                var summary = routes[0].summary;
                // Hiển thị khoảng cách và thời gian
                outputDiv.innerHTML = `
                    <div class="alert alert-success mb-0">
                        <i class="fa fa-road"></i> <b>${(summary.totalDistance / 1000).toFixed(1)} km</b> 
                        &nbsp;|&nbsp; 
                        <i class="fa fa-clock"></i> <b>${Math.round(summary.totalTime / 60)} phút</b> (Lái xe)
                    </div>`;
            }).addTo(map);
        } else {
            outputDiv.innerHTML = "Lỗi: Chưa tải thư viện chỉ đường.";
        }
    });

    map.on('locationerror', function(e) {
        outputDiv.innerHTML = "<span class='text-danger'>Không thể lấy vị trí của bạn. Hãy bật GPS.</span>";
    });
}

// Khởi chạy khi trang load xong
document.addEventListener('DOMContentLoaded', function () {
    if(document.getElementById('map')) {
        initMap();
    }
});