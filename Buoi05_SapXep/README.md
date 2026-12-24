# Buổi 05 – Sắp xếp

Họ tên: Ngô Phạm Gia Bảo · MSV: 12425003

## Bài đã làm
Bài 1, 2

## Cách chạy
```bash
dotnet run --project Buoi05_SapXep
```

*(Hoặc mở menu tương tác để nhập danh sách và chọn thuật toán sắp xếp: `dotnet run --project Buoi05_SapXep menu`)*

## Kết quả chạy
```
=== DANH SÁCH SINH VIÊN BAN ĐẦU ===
Mã SV       Họ Tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV01        Nguyễn Văn An              7.5     8.0     7.0      7.50
SV02        Trần Thị Bình              9.0     8.5     9.5      9.00
SV03        Lê Trí Trường              6.5     7.0     6.0      6.50
SV04        Phạm Minh Hùng             8.0     8.5     8.0      8.17
SV05        Lê Thị Hằng                7.0     7.5     8.0      7.50

=== Bài 1a: Sắp xếp Điểm TB giảm dần (Selection Sort) ===
Mã SV       Họ Tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV02        Trần Thị Bình              9.0     8.5     9.5      9.00
SV04        Phạm Minh Hùng             8.0     8.5     8.0      8.17
SV01        Nguyễn Văn An              7.5     8.0     7.0      7.50
SV05        Lê Thị Hằng                7.0     7.5     8.0      7.50
SV03        Lê Trí Trường              6.5     7.0     6.0      6.50

=== Bài 1b: Sắp xếp Điểm TB giảm dần (Bubble Sort) ===
Mã SV       Họ Tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV02        Trần Thị Bình              9.0     8.5     9.5      9.00
SV04        Phạm Minh Hùng             8.0     8.5     8.0      8.17
SV01        Nguyễn Văn An              7.5     8.0     7.0      7.50
SV05        Lê Thị Hằng                7.0     7.5     8.0      7.50
SV03        Lê Trí Trường              6.5     7.0     6.0      6.50

=== Bài 2a: Sắp xếp theo Họ tên A -> Z (Selection Sort) ===
Mã SV       Họ Tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV05        Lê Thị Hằng                7.0     7.5     8.0      7.50
SV03        Lê Trí Trường              6.5     7.0     6.0      6.50
SV01        Nguyễn Văn An              7.5     8.0     7.0      7.50
SV04        Phạm Minh Hùng             8.0     8.5     8.0      8.17
SV02        Trần Thị Bình              9.0     8.5     9.5      9.00

=== Bài 2b: Sắp xếp theo Họ tên A -> Z (Bubble Sort - CompareTo) ===
Mã SV       Họ Tên                   Môn 1   Môn 2   Môn 3       ĐTB
SV05        Lê Thị Hằng                7.0     7.5     8.0      7.50
SV03        Lê Trí Trường              6.5     7.0     6.0      6.50
SV01        Nguyễn Văn An              7.5     8.0     7.0      7.50
SV04        Phạm Minh Hùng             8.0     8.5     8.0      8.17
SV02        Trần Thị Bình              9.0     8.5     9.5      9.00
```
