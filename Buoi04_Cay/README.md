# Buổi 04 – Cây

Họ tên: Ngô Phạm Gia Bảo · MSV: 12425003

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6, 7, 8

## Cách chạy
```bash
dotnet run --project Buoi04_Cay
```

*(Hoặc mở menu tương tác để thao tác trực tiếp trên cây: `dotnet run --project Buoi04_Cay menu`)*

## Kết quả chạy
```
=== CẤU TRÚC CÂY NHỊ PHÂN MẪU ===
└─10
  ├─5
  │ ├─2
  │ └─8
  │   └─7
  └─16
    ├─13
    └─20

=== Bài 1: Đếm số nút trên cây nhị phân ===
-> Tổng số nút trên cây: 8

=== Bài 2: Tính tổng giá trị các nút trên cây nhị phân ===
-> Tổng giá trị các nút trên cây: 81

=== Bài 3: Hiển thị giá trị các nút trên cây nhị phân ===
-> Giá trị các nút trên cây: 10 5 2 8 7 16 13 20 

=== Bài 4: Hiển thị giá trị các nút chẵn trên cây ===
-> Các nút có giá trị chẵn: 10 2 8 16 20 

=== Bài 5: Đếm số lượng nút có giá trị chẵn trên cây ===
-> Số lượng nút có giá trị chẵn: 5

=== Bài 6: Đếm số con của một nút trên cây nhị phân ===
-> Nút 5 có 2 con trực tiếp (và tổng 3 nút con cháu).
-> Nút 10 có 2 con trực tiếp (và tổng 7 nút con cháu).
-> Nút 20 có 0 con trực tiếp (và tổng 0 nút con cháu).
-> Không tìm thấy nút 99 trên cây!

=== Bài 7: Hiển thị giá trị các nút trên cây con trái ===
-> Các nút trên cây con trái của gốc: 5 2 8 7 

=== Bài 8: Duyệt cây nhị phân theo các thứ tự ===
-> Duyệt tiền thứ tự (NLR): 10 5 2 8 7 16 13 20 
-> Duyệt trung thứ tự (LNR): 2 5 7 8 10 13 16 20 
-> Duyệt hậu thứ tự (LRN): 2 7 8 5 13 20 16 10 
-> Duyệt theo mức (BFS): 10 5 16 2 8 13 20 7 

=== Thêm nút mới (15) vào cây BST ===
└─10
  ├─5
  │ ├─2
  │ └─8
  │   └─7
  └─16
    ├─13
    │ └─15
    └─20
-> Duyệt LNR sau khi thêm 15: 2 5 7 8 10 13 15 16 20 
```
