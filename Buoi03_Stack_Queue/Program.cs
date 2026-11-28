using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi03_Stack_Queue
{
    // Lớp cho Bài 3: Function Call Stack
    public class Stk3
    {
        public string TenHam;
        public string ThamSo;

        public Stk3(string tenham, string thamso)
        {
            TenHam = tenham;
            ThamSo = thamso;
        }
    }

    // Lớp cho Bài 5: Gói tin
    public class GoiTin
    {
        public int MaGoi;
        public string NoiDung;

        public GoiTin(int magoi, string noidung)
        {
            MaGoi = magoi;
            NoiDung = noidung;
        }
    }

    // Lớp cho Bài 6: Khách hàng
    public class KhachHang
    {
        public int SoThuTu;
        public string TenKhach;
        public string DichVu;

        public KhachHang(int sothutu, string tenkhach, string dichvu)
        {
            SoThuTu = sothutu;
            TenKhach = tenkhach;
            DichVu = dichvu;
        }
    }

    class Program
    {
        #region Bài 1: Kiểm tra biểu thức toán học
        public static bool KiemTraBieuThuc(string str)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                    {
                        return false;
                    }
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }

        public static void Bai1(bool auto = true)
        {
            if (auto)
            {
                string[] bieuThucMau = {
                    "{[()]}",
                    "((a + b) * (c - d))",
                    "[(a + b])",
                    "((x + y) * z",
                    "[a + {b - (c * d)}]"
                };

                Console.WriteLine("Kiểm tra tính hợp lệ của các biểu thức dấu ngoặc:");
                foreach (var bt in bieuThucMau)
                {
                    bool hopLe = KiemTraBieuThuc(bt);
                    Console.WriteLine($"  - Biểu thức: \"{bt}\" -> {(hopLe ? "Hợp lệ" : "Không hợp lệ")}");
                }
            }
            else
            {
                Console.Write("Nhập biểu thức cần kiểm tra: ");
                string? str = Console.ReadLine();
                if (string.IsNullOrEmpty(str)) str = "{[()]}";
                if (KiemTraBieuThuc(str))
                {
                    Console.WriteLine($"Biểu thức \"{str}\" hợp lệ");
                }
                else
                {
                    Console.WriteLine($"Biểu thức \"{str}\" không hợp lệ");
                }
            }
        }
        #endregion

        #region Bài 2: Mô phỏng lịch sử trình duyệt web
        public static void Bai2(bool auto = true)
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string trangHienTai = "Trang chủ";

            if (auto)
            {
                Console.WriteLine($"Trang ban đầu: [{trangHienTai}]");

                void TruyCap(string link)
                {
                    backStack.Push(trangHienTai);
                    trangHienTai = link;
                    forwardStack.Clear();
                    Console.WriteLine($"-> Truy cập trang mới: [{trangHienTai}]");
                }

                void Back()
                {
                    if (backStack.Count == 0)
                    {
                        Console.WriteLine("-> Không có trang trước để Back!");
                    }
                    else
                    {
                        forwardStack.Push(trangHienTai);
                        trangHienTai = backStack.Pop();
                        Console.WriteLine($"-> Back về: [{trangHienTai}]");
                    }
                }

                void Forward()
                {
                    if (forwardStack.Count == 0)
                    {
                        Console.WriteLine("-> Không có trang sau để Forward!");
                    }
                    else
                    {
                        backStack.Push(trangHienTai);
                        trangHienTai = forwardStack.Pop();
                        Console.WriteLine($"-> Forward tới: [{trangHienTai}]");
                    }
                }

                TruyCap("google.com");
                TruyCap("github.com/giabao14076969-web");
                TruyCap("utehy.edu.vn");

                Console.WriteLine("\n[Mô phỏng thao tác điều hướng]");
                Back();     // Về github
                Back();     // Về google
                Forward();  // Tới github
                TruyCap("stackoverflow.com"); // Mở trang mới (forward stack bị xóa)
                Back();     // Về github
                Console.WriteLine($"Trang hiện tại kết thúc: [{trangHienTai}]");
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("\nTrang hiện tại: " + trangHienTai);
                    Console.WriteLine("1. Trang mới");
                    Console.WriteLine("2. Trang trước");
                    Console.WriteLine("3. Trang sau");
                    Console.WriteLine("0. Quay lại");
                    Console.Write("Chọn: ");
                    string? chon = Console.ReadLine();

                    if (chon == "1")
                    {
                        Console.Write("Nhập đường link trang mới: ");
                        string? link = Console.ReadLine();
                        if (string.IsNullOrEmpty(link)) link = "google.com";
                        backStack.Push(trangHienTai);
                        trangHienTai = link;
                        forwardStack.Clear();
                    }
                    else if (chon == "2")
                    {
                        if (backStack.Count == 0) // Sửa lỗi so với code gốc (gốc check forwardStack)
                        {
                            Console.WriteLine("Không có trang trước");
                        }
                        else
                        {
                            forwardStack.Push(trangHienTai);
                            trangHienTai = backStack.Pop();
                        }
                    }
                    else if (chon == "3")
                    {
                        if (forwardStack.Count == 0)
                        {
                            Console.WriteLine("Không có trang sau");
                        }
                        else
                        {
                            backStack.Push(trangHienTai);
                            trangHienTai = forwardStack.Pop();
                        }
                    }
                    else if (chon == "0")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Lựa chọn không hợp lệ");
                    }
                }
            }
        }
        #endregion

        #region Bài 3: Mô phỏng Function Call Stack
        public static void Bai3(bool auto = true)
        {
            Stack<Stk3> callStack = new Stack<Stk3>();

            if (auto)
            {
                Console.WriteLine("[Mô phỏng chuỗi gọi hàm và thoát hàm (LIFO)]");

                void GoiHam(string ten, string ts)
                {
                    callStack.Push(new Stk3(ten, ts));
                    Console.WriteLine($"-> Gọi hàm: {ten}({ts}) | Số hàm trong Stack: {callStack.Count}");
                }

                void KetThucHam()
                {
                    if (callStack.Count == 0)
                    {
                        Console.WriteLine("Không có hàm nào đang chạy!");
                    }
                    else
                    {
                        Stk3 hamXong = callStack.Pop();
                        Console.WriteLine($"<- Đã kết thúc hàm: {hamXong.TenHam}");
                        if (callStack.Count > 0)
                        {
                            Console.WriteLine($"   Quay lại hàm: {callStack.Peek().TenHam}({callStack.Peek().ThamSo})");
                        }
                        else
                        {
                            Console.WriteLine("   Call Stack trống, hoàn thành chương trình!");
                        }
                    }
                }

                GoiHam("Main", "args[]");
                GoiHam("DocDuLieu", "input.txt");
                GoiHam("KiemTraDuLieu", "data");
                KetThucHam(); // Kết thúc KiemTraDuLieu -> về DocDuLieu
                KetThucHam(); // Kết thúc DocDuLieu -> về Main
                GoiHam("XuLyDuLieu", "n = 100");
                KetThucHam(); // Kết thúc XuLyDuLieu -> về Main
                KetThucHam(); // Kết thúc Main -> Call stack trống
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("\nSố hàm đang chạy: " + callStack.Count);
                    Console.WriteLine("1. Gọi hàm mới");
                    Console.WriteLine("2. Kết thúc hàm hiện tại");
                    Console.WriteLine("0. Quay lại");
                    Console.Write("Chọn: ");
                    string? chon = Console.ReadLine();

                    if (chon == "1")
                    {
                        Console.Write("Nhập tên hàm: ");
                        string? tenham = Console.ReadLine();
                        Console.Write("Nhập tham số: ");
                        string? thamso = Console.ReadLine();

                        callStack.Push(new Stk3(tenham ?? "", thamso ?? ""));
                        Console.WriteLine("Đang chạy hàm: " + tenham + "(" + thamso + ")");
                    }
                    else if (chon == "2")
                    {
                        if (callStack.Count == 0)
                        {
                            Console.WriteLine("Không có hàm nào đang chạy!");
                        }
                        else
                        {
                            Stk3 hamxong = callStack.Pop();
                            Console.WriteLine("Đã kết thúc hàm: " + hamxong.TenHam);
                            if (callStack.Count > 0)
                            {
                                Console.WriteLine("Quay lại hàm: " + callStack.Peek().TenHam);
                            }
                        }
                    }
                    else if (chon == "0")
                    {
                        break;
                    }
                }
            }
        }
        #endregion

        #region Bài 4: Mô phỏng hệ thống in ấn
        public static void Bai4(bool auto = true)
        {
            Queue<string> hangDoiIn = new Queue<string>();

            if (auto)
            {
                Console.WriteLine("[Mô phỏng hàng đợi in ấn tài liệu (FIFO)]");

                void ThemTaiLieu(string tailieu)
                {
                    hangDoiIn.Enqueue(tailieu);
                    Console.WriteLine($"-> Đã thêm vào hàng đợi in: \"{tailieu}\" (Đang chờ: {hangDoiIn.Count})");
                }

                void InTaiLieu()
                {
                    if (hangDoiIn.Count == 0)
                    {
                        Console.WriteLine("Hàng đợi in trống!");
                    }
                    else
                    {
                        string tailieu = hangDoiIn.Dequeue();
                        Console.WriteLine($"<- Đang in tài liệu: \"{tailieu}\" | Còn lại trong hàng đợi: {hangDoiIn.Count}");
                    }
                }

                ThemTaiLieu("BaoCao_CTDLGT_NgoPhamGiaBao.docx");
                ThemTaiLieu("Slide_ThuyetTrinh_Buoi03.pptx");
                ThemTaiLieu("DeThi_ThuNghiem.pdf");

                Console.WriteLine("\n[Bắt đầu tiến trình in lần lượt]");
                InTaiLieu();
                InTaiLieu();
                ThemTaiLieu("BangDiem_SinhVien.xlsx");
                InTaiLieu();
                InTaiLieu();
                InTaiLieu(); // Thử in khi trống
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("\nSố tài liệu đang chờ: " + hangDoiIn.Count);
                    Console.WriteLine("1. Thêm yêu cầu in");
                    Console.WriteLine("2. In tài liệu tiếp theo");
                    Console.WriteLine("0. Quay lại");
                    Console.Write("Chọn: ");
                    string? chon = Console.ReadLine();

                    if (chon == "1")
                    {
                        Console.Write("Nhập tên tài liệu: ");
                        string? tailieu = Console.ReadLine();
                        hangDoiIn.Enqueue(tailieu ?? "");
                        Console.WriteLine("Đã thêm tài liệu: " + tailieu);
                    }
                    else if (chon == "2")
                    {
                        if (hangDoiIn.Count == 0)
                        {
                            Console.WriteLine("Hàng đợi in trống!");
                        }
                        else
                        {
                            string tailieuin = hangDoiIn.Dequeue();
                            Console.WriteLine("Đang in tài liệu: " + tailieuin);
                        }
                    }
                    else if (chon == "0")
                    {
                        break;
                    }
                }
            }
        }
        #endregion

        #region Bài 5: Mô phỏng đường truyền dữ liệu
        public static void Bai5(bool auto = true)
        {
            Queue<GoiTin> duongTruyen = new Queue<GoiTin>();
            int demGoiTin = 0;

            if (auto)
            {
                Console.WriteLine("[Mô phỏng truyền nhận gói tin qua mạng (FIFO)]");

                void GuiGoi(string noidung)
                {
                    demGoiTin++;
                    duongTruyen.Enqueue(new GoiTin(demGoiTin, noidung));
                    Console.WriteLine($"-> Gửi gói tin #{demGoiTin}: \"{noidung}\" (Hàng đợi truyền: {duongTruyen.Count})");
                }

                void NhanGoi()
                {
                    if (duongTruyen.Count == 0)
                    {
                        Console.WriteLine("Đường truyền trống!");
                    }
                    else
                    {
                        GoiTin gt = duongTruyen.Dequeue();
                        Console.WriteLine($"<- Nhận & xử lý gói tin #{gt.MaGoi}: \"{gt.NoiDung}\"");
                    }
                }

                GuiGoi("SYN (Yêu cầu kết nối)");
                GuiGoi("SYN-ACK (Xác nhận kết nối)");
                GuiGoi("ACK (Hoàn tất bắt tay 3 bước)");
                GuiGoi("HTTP GET /index.html");

                Console.WriteLine("\n[Xử lý các gói tin trên đường truyền]");
                NhanGoi();
                NhanGoi();
                GuiGoi("HTTP 200 OK (Truyền tải HTML)");
                NhanGoi();
                NhanGoi();
                NhanGoi();
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("\nSố gói tin trên đường truyền: " + duongTruyen.Count);
                    Console.WriteLine("1. Gửi gói tin");
                    Console.WriteLine("2. Nhận và xử lý gói tin");
                    Console.WriteLine("0. Quay lại");
                    Console.Write("Chọn: ");
                    string? chon = Console.ReadLine();

                    if (chon == "1")
                    {
                        demGoiTin++;
                        Console.Write("Nhập nội dung gói tin: ");
                        string? noidung = Console.ReadLine();
                        duongTruyen.Enqueue(new GoiTin(demGoiTin, noidung ?? ""));
                        Console.WriteLine("Đã gửi gói tin số " + demGoiTin);
                    }
                    else if (chon == "2")
                    {
                        if (duongTruyen.Count == 0)
                        {
                            Console.WriteLine("Đường truyền trống!");
                        }
                        else
                        {
                            GoiTin gt = duongTruyen.Dequeue();
                            Console.WriteLine("Đã nhận gói tin số " + gt.MaGoi + ": " + gt.NoiDung);
                        }
                    }
                    else if (chon == "0")
                    {
                        break;
                    }
                }
            }
        }
        #endregion

        #region Bài 6: Mô phỏng hàng đợi ngân hàng / DVKH
        public static void Bai6(bool auto = true)
        {
            Queue<KhachHang> hangDoi = new Queue<KhachHang>();
            int soThuTu = 0;

            if (auto)
            {
                Console.WriteLine("[Mô phỏng hàng đợi phục vụ khách hàng tại quầy giao dịch (FIFO)]");

                void LaySo(string ten, string dv)
                {
                    soThuTu++;
                    hangDoi.Enqueue(new KhachHang(soThuTu, ten, dv));
                    Console.WriteLine($"-> Khách hàng: {ten} lấy số #{soThuTu} | Dịch vụ: {dv} (Đang chờ: {hangDoi.Count})");
                }

                void PhucVu()
                {
                    if (hangDoi.Count == 0)
                    {
                        Console.WriteLine("Không có khách hàng nào đang chờ!");
                    }
                    else
                    {
                        KhachHang kh = hangDoi.Dequeue();
                        Console.WriteLine($"<- Mời khách số #{kh.SoThuTu}: {kh.TenKhach} vào quầy thực hiện: {kh.DichVu}");
                    }
                }

                LaySo("Nguyễn Văn A", "Mở tài khoản thanh toán");
                LaySo("Trần Thị B", "Gửi tiết kiệm 100 triệu");
                LaySo("Lê Văn C", "Đăng ký thẻ tín dụng");

                Console.WriteLine("\n[Quầy giao dịch tiến hành phục vụ]");
                PhucVu();
                LaySo("Phạm Minh D", "Vay vốn tiêu dùng");
                PhucVu();
                PhucVu();
                PhucVu();
                PhucVu(); // Thử gọi khi hết khách
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("\nSố khách đang chờ: " + hangDoi.Count);
                    Console.WriteLine("1. Khách hàng đến lấy số");
                    Console.WriteLine("2. Phục vụ khách tiếp theo");
                    Console.WriteLine("0. Quay lại");
                    Console.Write("Chọn: ");
                    string? chon = Console.ReadLine();

                    if (chon == "1")
                    {
                        soThuTu++;
                        Console.Write("Nhập tên khách hàng: ");
                        string? tenkhach = Console.ReadLine();
                        Console.Write("Nhập loại dịch vụ: ");
                        string? dichvu = Console.ReadLine();

                        hangDoi.Enqueue(new KhachHang(soThuTu, tenkhach ?? "", dichvu ?? ""));
                        Console.WriteLine("Khách " + tenkhach + " nhận số thứ tự: " + soThuTu);
                    }
                    else if (chon == "2")
                    {
                        if (hangDoi.Count == 0)
                        {
                            Console.WriteLine("Không có khách hàng nào đang chờ!");
                        }
                        else
                        {
                            KhachHang kh = hangDoi.Dequeue();
                            Console.WriteLine("Mời khách số " + kh.SoThuTu + " - " + kh.TenKhach + " làm dịch vụ: " + kh.DichVu);
                        }
                    }
                    else if (chon == "0")
                    {
                        break;
                    }
                }
            }
        }
        #endregion

        static void ChayTatCa()
        {
            Console.WriteLine("=== Bài 1: Kiểm tra tính hợp lệ của biểu thức toán học (Stack) ===");
            Bai1(auto: true);

            Console.WriteLine("\n=== Bài 2: Mô phỏng lịch sử duyệt web (Back & Forward Stack) ===");
            Bai2(auto: true);

            Console.WriteLine("\n=== Bài 3: Mô phỏng Function Call Stack (LIFO) ===");
            Bai3(auto: true);

            Console.WriteLine("\n=== Bài 4: Mô phỏng hệ thống in ấn tài liệu (Print Queue - FIFO) ===");
            Bai4(auto: true);

            Console.WriteLine("\n=== Bài 5: Mô phỏng đường truyền gói tin mạng (Packet Queue - FIFO) ===");
            Bai5(auto: true);

            Console.WriteLine("\n=== Bài 6: Mô phỏng hàng đợi ngân hàng / dịch vụ khách hàng (Queue - FIFO) ===");
            Bai6(auto: true);
        }

        static void ChayMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU BÀI TẬP STACK & QUEUE (BUỔI 03) ===");
                Console.WriteLine("1. Bài 1: Kiểm tra biểu thức toán học");
                Console.WriteLine("2. Bài 2: Mô phỏng lịch sử trình duyệt web");
                Console.WriteLine("3. Bài 3: Mô phỏng Function Call Stack");
                Console.WriteLine("4. Bài 4: Mô phỏng hệ thống in ấn");
                Console.WriteLine("5. Bài 5: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine("6. Bài 6: Mô phỏng hàng đợi ngân hàng / DVKH");
                Console.WriteLine("A. Chạy tất cả các bài");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài: ");
                string? chon = Console.ReadLine();

                switch (chon?.ToUpper())
                {
                    case "1": Bai1(auto: false); break;
                    case "2": Bai2(auto: false); break;
                    case "3": Bai3(auto: false); break;
                    case "4": Bai4(auto: false); break;
                    case "5": Bai5(auto: false); break;
                    case "6": Bai6(auto: false); break;
                    case "A": ChayTatCa(); break;
                    case "0": return;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (args.Length > 0 && args[0].ToLower() == "menu")
            {
                ChayMenu();
            }
            else
            {
                ChayTatCa();
            }
        }
    }
}
