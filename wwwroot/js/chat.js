"use strict";

// Tạo kết nối đến ChatHub
var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

// Lắng nghe sự kiện "ReceiveMessage" từ Server
connection.on("ReceiveMessage", function (user, message) {
    var li = document.createElement("li");
    li.className = "list-group-item border-0 d-flex align-items-center mb-2";
    
    // Giao diện tin nhắn
    li.innerHTML = `
        <div class="bg-light rounded p-2 px-3 shadow-sm" style="max-width: 80%;">
            <strong class="d-block text-primary small mb-1">${user}</strong>
            <span class="text-dark">${message}</span>
        </div>
    `;
    
    var msgList = document.getElementById("messagesList");
    if(msgList) {
        msgList.appendChild(li);
        // Tự động cuộn xuống cuối danh sách
        msgList.scrollTop = msgList.scrollHeight;
    }
});

// Bắt đầu kết nối
connection.start().then(function () {
    console.log("Connected to ChatHub");
    var btnSend = document.getElementById("sendButton");
    if(btnSend) btnSend.disabled = false;
}).catch(function (err) {
    return console.error(err.toString());
});

// Xử lý sự kiện click nút Gửi
var btnSend = document.getElementById("sendButton");
if(btnSend) {
    btnSend.addEventListener("click", function (event) {
        var user = document.getElementById("userInput").value;
        var message = document.getElementById("messageInput").value;
        
        if(message.trim() !== "") {
            // Gọi hàm SendMessage trên Server
            connection.invoke("SendMessage", user, message).catch(function (err) {
                return console.error(err.toString());
            });
            document.getElementById("messageInput").value = ""; 
        }
        event.preventDefault();
    });
}