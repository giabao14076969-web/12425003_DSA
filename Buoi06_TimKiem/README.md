# Buổi 06 – Tìm kiếm

Họ tên: Ngô Phạm Gia Bảo · MSV: 12425003

## Bài đã làm
Bài 1, 2

## Cách chạy
```bash
dotnet run --project Buoi06_TimKiem
```

*(Hoặc mở menu tương tác để thao tác từng bài: `dotnet run --project Buoi06_TimKiem menu`)*

## Kết quả chạy
```
=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự & Tìm kiếm nhị phân) ===
1. Danh bạ ban đầu:
STT   | Tên người dùng            | Số điện thoại  
1     | Nguyen Van An             | 0912345678     
2     | Tran Thi Binh             | 0987654321     
3     | Le Hoang Cuong            | 0905112233     
4     | Pham Minh Dung            | 0933445566     
5     | Hoang Thu Ha              | 0977889900     

2. Tìm kiếm tuần tự (từ khóa "0987"):
Kết quả tìm kiếm tuần tự với từ khóa "0987":
-> [2] Tran Thi Binh - SĐT: 0987654321

3. Sắp xếp danh bạ theo tên A -> Z:
STT   | Tên người dùng            | Số điện thoại  
1     | Hoang Thu Ha              | 0977889900     
2     | Le Hoang Cuong            | 0905112233     
3     | Nguyen Van An             | 0912345678     
4     | Pham Minh Dung            | 0933445566     
5     | Tran Thi Binh             | 0987654321     

4. Tìm kiếm nhị phân theo tên "Pham Minh Dung":
-> Tìm thấy tại vị trí 4: Pham Minh Dung - SĐT: 0933445566

5. Thêm "Ngo Pham Gia Bao" và xóa "Tran Thi Binh":
STT   | Tên người dùng            | Số điện thoại  
1     | Hoang Thu Ha              | 0977889900     
2     | Le Hoang Cuong            | 0905112233     
3     | Ngo Pham Gia Bao          | 0999888777     
4     | Nguyen Van An             | 0912345678     
5     | Pham Minh Dung            | 0933445566     

=== Bài 2: Quản lý sinh viên bằng Cây nhị phân tìm kiếm (BST) ===
1. Danh sách sinh viên tăng dần theo Mã SV (LNR):
Mã SV        | Tên sinh viên             |    Điểm TB
SV01         | Nguyen Van An             |       8.10
SV02         | Tran Thi Binh             |       9.00
SV03         | Le Hoang Cuong            |       7.20
SV04         | Pham Minh Dung            |       7.80
SV05         | Hoang Thu Ha              |       8.50

2. Thêm sinh viên SV06 (Ngo Pham Gia Bao, ĐTB 8.80):
Mã SV        | Tên sinh viên             |    Điểm TB
SV01         | Nguyen Van An             |       8.10
SV02         | Tran Thi Binh             |       9.00
SV03         | Le Hoang Cuong            |       7.20
SV04         | Pham Minh Dung            |       7.80
SV05         | Hoang Thu Ha              |       8.50
SV06         | Ngo Pham Gia Bao          |       8.80

3. Tìm kiếm sinh viên mã "SV02":
-> Tìm thấy: Mã SV: SV02 | Tên: Tran Thi Binh | ĐTB: 9.00

4. Xóa sinh viên mã "SV03" khỏi cây BST:
Mã SV        | Tên sinh viên             |    Điểm TB
SV01         | Nguyen Van An             |       8.10
SV02         | Tran Thi Binh             |       9.00
SV04         | Pham Minh Dung            |       7.80
SV05         | Hoang Thu Ha              |       8.50
SV06         | Ngo Pham Gia Bao          |       8.80
```
