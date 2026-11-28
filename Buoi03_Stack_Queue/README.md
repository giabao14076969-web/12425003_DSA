# Buổi 03 – Stack và Queue

Họ tên: Ngô Phạm Gia Bảo · MSV: 12425003

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
```bash
dotnet run --project Buoi03_Stack_Queue
```

*(Hoặc mở menu tương tác để nhập dữ liệu tùy ý từng bài: `dotnet run --project Buoi03_Stack_Queue menu`)*

## Kết quả chạy
```
=== Bài 1: Kiểm tra tính hợp lệ của biểu thức toán học (Stack) ===
Kiểm tra tính hợp lệ của các biểu thức dấu ngoặc:
  - Biểu thức: "{[()]}" -> Hợp lệ
  - Biểu thức: "((a + b) * (c - d))" -> Hợp lệ
  - Biểu thức: "[(a + b])" -> Không hợp lệ
  - Biểu thức: "((x + y) * z" -> Không hợp lệ
  - Biểu thức: "[a + {b - (c * d)}]" -> Hợp lệ

=== Bài 2: Mô phỏng lịch sử duyệt web (Back & Forward Stack) ===
Trang ban đầu: [Trang chủ]
-> Truy cập trang mới: [google.com]
-> Truy cập trang mới: [github.com/giabao14076969-web]
-> Truy cập trang mới: [utehy.edu.vn]

[Mô phỏng thao tác điều hướng]
-> Back về: [github.com/giabao14076969-web]
-> Back về: [google.com]
-> Forward tới: [github.com/giabao14076969-web]
-> Truy cập trang mới: [stackoverflow.com]
-> Back về: [github.com/giabao14076969-web]
Trang hiện tại kết thúc: [github.com/giabao14076969-web]

=== Bài 3: Mô phỏng Function Call Stack (LIFO) ===
[Mô phỏng chuỗi gọi hàm và thoát hàm (LIFO)]
-> Gọi hàm: Main(args[]) | Số hàm trong Stack: 1
-> Gọi hàm: DocDuLieu(input.txt) | Số hàm trong Stack: 2
-> Gọi hàm: KiemTraDuLieu(data) | Số hàm trong Stack: 3
<- Đã kết thúc hàm: KiemTraDuLieu
   Quay lại hàm: DocDuLieu(input.txt)
<- Đã kết thúc hàm: DocDuLieu
   Quay lại hàm: Main(args[])
-> Gọi hàm: XuLyDuLieu(n = 100) | Số hàm trong Stack: 2
<- Đã kết thúc hàm: XuLyDuLieu
   Quay lại hàm: Main(args[])
<- Đã kết thúc hàm: Main
   Call Stack trống, hoàn thành chương trình!

=== Bài 4: Mô phỏng hệ thống in ấn tài liệu (Print Queue - FIFO) ===
[Mô phỏng hàng đợi in ấn tài liệu (FIFO)]
-> Đã thêm vào hàng đợi in: "BaoCao_CTDLGT_NgoPhamGiaBao.docx" (Đang chờ: 1)
-> Đã thêm vào hàng đợi in: "Slide_ThuyetTrinh_Buoi03.pptx" (Đang chờ: 2)
-> Đã thêm vào hàng đợi in: "DeThi_ThuNghiem.pdf" (Đang chờ: 3)

[Bắt đầu tiến trình in lần lượt]
<- Đang in tài liệu: "BaoCao_CTDLGT_NgoPhamGiaBao.docx" | Còn lại trong hàng đợi: 2
<- Đang in tài liệu: "Slide_ThuyetTrinh_Buoi03.pptx" | Còn lại trong hàng đợi: 1
-> Đã thêm vào hàng đợi in: "BangDiem_SinhVien.xlsx" (Đang chờ: 2)
<- Đang in tài liệu: "DeThi_ThuNghiem.pdf" | Còn lại trong hàng đợi: 1
<- Đang in tài liệu: "BangDiem_SinhVien.xlsx" | Còn lại trong hàng đợi: 0
Hàng đợi in trống!

=== Bài 5: Mô phỏng đường truyền gói tin mạng (Packet Queue - FIFO) ===
[Mô phỏng truyền nhận gói tin qua mạng (FIFO)]
-> Gửi gói tin #1: "SYN (Yêu cầu kết nối)" (Hàng đợi truyền: 1)
-> Gửi gói tin #2: "SYN-ACK (Xác nhận kết nối)" (Hàng đợi truyền: 2)
-> Gửi gói tin #3: "ACK (Hoàn tất bắt tay 3 bước)" (Hàng đợi truyền: 3)
-> Gửi gói tin #4: "HTTP GET /index.html" (Hàng đợi truyền: 4)

[Xử lý các gói tin trên đường truyền]
<- Nhận & xử lý gói tin #1: "SYN (Yêu cầu kết nối)"
<- Nhận & xử lý gói tin #2: "SYN-ACK (Xác nhận kết nối)"
-> Gửi gói tin #5: "HTTP 200 OK (Truyền tải HTML)" (Hàng đợi truyền: 3)
<- Nhận & xử lý gói tin #3: "ACK (Hoàn tất bắt tay 3 bước)"
<- Nhận & xử lý gói tin #4: "HTTP GET /index.html"
<- Nhận & xử lý gói tin #5: "HTTP 200 OK (Truyền tải HTML)"

=== Bài 6: Mô phỏng hàng đợi ngân hàng / dịch vụ khách hàng (Queue - FIFO) ===
[Mô phỏng hàng đợi phục vụ khách hàng tại quầy giao dịch (FIFO)]
-> Khách hàng: Nguyễn Văn A lấy số #1 | Dịch vụ: Mở tài khoản thanh toán (Đang chờ: 1)
-> Khách hàng: Trần Thị B lấy số #2 | Dịch vụ: Gửi tiết kiệm 100 triệu (Đang chờ: 2)
-> Khách hàng: Lê Văn C lấy số #3 | Dịch vụ: Đăng ký thẻ tín dụng (Đang chờ: 3)

[Quầy giao dịch tiến hành phục vụ]
<- Mời khách số #1: Nguyễn Văn A vào quầy thực hiện: Mở tài khoản thanh toán
-> Khách hàng: Phạm Minh D lấy số #4 | Dịch vụ: Vay vốn tiêu dùng (Đang chờ: 3)
<- Mời khách số #2: Trần Thị B vào quầy thực hiện: Gửi tiết kiệm 100 triệu
<- Mời khách số #3: Lê Văn C vào quầy thực hiện: Đăng ký thẻ tín dụng
<- Mời khách số #4: Phạm Minh D vào quầy thực hiện: Vay vốn tiêu dùng
Không có khách hàng nào đang chờ!
```
