using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    class NguoiDung
    {
        public string Ten;
        public string SoDienThoai;

        public NguoiDung(string ten, string sdt)
        {
            Ten = ten;
            SoDienThoai = sdt;
        }
    }

    class QuanLyDanhBa
    {
        public List<NguoiDung> DanhBa = new List<NguoiDung>();

        public void TaoDuLieuMau()
        {
            DanhBa.Clear();
            DanhBa.Add(new NguoiDung("Nguyen Van An", "0912345678"));
            DanhBa.Add(new NguoiDung("Tran Thi Binh", "0987654321"));
            DanhBa.Add(new NguoiDung("Le Hoang Cuong", "0905112233"));
            DanhBa.Add(new NguoiDung("Pham Minh Dung", "0933445566"));
            DanhBa.Add(new NguoiDung("Hoang Thu Ha", "0977889900"));
        }

        public void NhapDanhSach()
        {
            DanhBa.Clear();
            Console.Write("Nhập số lượng người dùng: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($" Nhập người dùng thứ {i + 1} ");
                Console.Write("Tên người dùng: ");
                string ten = Console.ReadLine() ?? "";
                Console.Write("Số điện thoại: ");
                string sdt = Console.ReadLine() ?? "";
                DanhBa.Add(new NguoiDung(ten, sdt));
            }
        }

        public void HienThiDanhSach()
        {
            if (DanhBa.Count == 0)
            {
                Console.WriteLine("Danh bạ trống!");
                return;
            }
            Console.WriteLine("{0,-5} | {1,-25} | {2,-15}", "STT", "Tên người dùng", "Số điện thoại");
            for (int i = 0; i < DanhBa.Count; i++)
            {
                Console.WriteLine("{0,-5} | {1,-25} | {2,-15}", i + 1, DanhBa[i].Ten, DanhBa[i].SoDienThoai);
            }
        }

        public void TimKiemTuanTu(string tuKhoa)
        {
            bool timThay = false;
            Console.WriteLine($"Kết quả tìm kiếm tuần tự với từ khóa \"{tuKhoa}\":");
            for (int i = 0; i < DanhBa.Count; i++)
            {
                if (DanhBa[i].Ten.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    DanhBa[i].SoDienThoai.Contains(tuKhoa))
                {
                    Console.WriteLine($"-> [{i + 1}] {DanhBa[i].Ten} - SĐT: {DanhBa[i].SoDienThoai}");
                    timThay = true;
                }
            }
            if (!timThay) Console.WriteLine("-> Không tìm thấy người dùng phù hợp!");
        }

        public void SapXepTheoTen()
        {
            int n = DanhBa.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(DanhBa[j].Ten, DanhBa[j + 1].Ten, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        NguoiDung temp = DanhBa[j];
                        DanhBa[j] = DanhBa[j + 1];
                        DanhBa[j + 1] = temp;
                    }
                }
            }
        }

        public int TimKiemNhiPhanTheoTen(string tenCanTim)
        {
            SapXepTheoTen();
            int left = 0;
            int right = DanhBa.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(DanhBa[mid].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        public void ThemNguoiDung(string ten, string sdt)
        {
            DanhBa.Add(new NguoiDung(ten, sdt));
        }

        public bool XoaNguoiDung(string ten)
        {
            for (int i = 0; i < DanhBa.Count; i++)
            {
                if (string.Equals(DanhBa[i].Ten, ten, StringComparison.OrdinalIgnoreCase))
                {
                    DanhBa.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }

    class SinhVien
    {
        public string MaSV;
        public string TenSV;
        public double DiemTB;

        public SinhVien(string maSV, string tenSV, double diemTB)
        {
            MaSV = maSV;
            TenSV = tenSV;
            DiemTB = diemTB;
        }
    }

    class NodeBST
    {
        public SinhVien Data;
        public NodeBST? Left;
        public NodeBST? Right;

        public NodeBST(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    class CayBSTSinhVien
    {
        public NodeBST? Root;

        public void TaoDuLieuMau()
        {
            Root = null;
            Them(new SinhVien("SV03", "Le Hoang Cuong", 7.2));
            Them(new SinhVien("SV01", "Nguyen Van An", 8.1));
            Them(new SinhVien("SV05", "Hoang Thu Ha", 8.5));
            Them(new SinhVien("SV02", "Tran Thi Binh", 9.0));
            Them(new SinhVien("SV04", "Pham Minh Dung", 7.8));
        }

        public void Them(SinhVien sv)
        {
            Root = ThemDeQuy(Root, sv);
        }

        private NodeBST ThemDeQuy(NodeBST? node, SinhVien sv)
        {
            if (node == null) return new NodeBST(sv);
            int cmp = string.Compare(sv.MaSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                node.Left = ThemDeQuy(node.Left, sv);
            else if (cmp > 0)
                node.Right = ThemDeQuy(node.Right, sv);
            else
                Console.WriteLine($"Mã sinh viên {sv.MaSV} đã tồn tại trên cây!");
            return node;
        }

        public SinhVien? TimKiem(string maSV)
        {
            NodeBST? curr = Root;
            while (curr != null)
            {
                int cmp = string.Compare(maSV, curr.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return curr.Data;
                if (cmp < 0) curr = curr.Left;
                else curr = curr.Right;
            }
            return null;
        }

        public void Xoa(string maSV)
        {
            Root = XoaDeQuy(Root, maSV);
        }

        private NodeBST? XoaDeQuy(NodeBST? node, string maSV)
        {
            if (node == null) return null;
            int cmp = string.Compare(maSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                node.Left = XoaDeQuy(node.Left, maSV);
            else if (cmp > 0)
                node.Right = XoaDeQuy(node.Right, maSV);
            else
            {
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;
                NodeBST minNode = TimNhoNhat(node.Right);
                node.Data = minNode.Data;
                node.Right = XoaDeQuy(node.Right, minNode.Data.MaSV);
            }
            return node;
        }

        private NodeBST TimNhoNhat(NodeBST node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        public void HienThiTangDan()
        {
            if (Root == null)
            {
                Console.WriteLine("Cây sinh viên rỗng!");
                return;
            }
            Console.WriteLine("{0,-12} | {1,-25} | {2,10}", "Mã SV", "Tên sinh viên", "Điểm TB");
            DuyetLNR(Root);
        }

        private void DuyetLNR(NodeBST? node)
        {
            if (node == null) return;
            DuyetLNR(node.Left);
            Console.WriteLine("{0,-12} | {1,-25} | {2,10:F2}", node.Data.MaSV, node.Data.TenSV, node.Data.DiemTB);
            DuyetLNR(node.Right);
        }
    }

    class Program
    {
        static void ChayTatCa()
        {
            Console.WriteLine("=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự & Tìm kiếm nhị phân) ===");
            QuanLyDanhBa ql = new QuanLyDanhBa();
            ql.TaoDuLieuMau();
            Console.WriteLine("1. Danh bạ ban đầu:");
            ql.HienThiDanhSach();

            Console.WriteLine("\n2. Tìm kiếm tuần tự (từ khóa \"0987\"):");
            ql.TimKiemTuanTu("0987");

            Console.WriteLine("\n3. Sắp xếp danh bạ theo tên A -> Z:");
            ql.SapXepTheoTen();
            ql.HienThiDanhSach();

            Console.WriteLine("\n4. Tìm kiếm nhị phân theo tên \"Pham Minh Dung\":");
            int idx = ql.TimKiemNhiPhanTheoTen("Pham Minh Dung");
            if (idx != -1)
                Console.WriteLine($"-> Tìm thấy tại vị trí {idx + 1}: {ql.DanhBa[idx].Ten} - SĐT: {ql.DanhBa[idx].SoDienThoai}");
            else
                Console.WriteLine("-> Không tìm thấy!");

            Console.WriteLine("\n5. Thêm \"Ngo Pham Gia Bao\" và xóa \"Tran Thi Binh\":");
            ql.ThemNguoiDung("Ngo Pham Gia Bao", "0999888777");
            ql.XoaNguoiDung("Tran Thi Binh");
            ql.SapXepTheoTen();
            ql.HienThiDanhSach();

            Console.WriteLine("\n=== Bài 2: Quản lý sinh viên bằng Cây nhị phân tìm kiếm (BST) ===");
            CayBSTSinhVien bst = new CayBSTSinhVien();
            bst.TaoDuLieuMau();
            Console.WriteLine("1. Danh sách sinh viên tăng dần theo Mã SV (LNR):");
            bst.HienThiTangDan();

            Console.WriteLine("\n2. Thêm sinh viên SV06 (Ngo Pham Gia Bao, ĐTB 8.80):");
            bst.Them(new SinhVien("SV06", "Ngo Pham Gia Bao", 8.8));
            bst.HienThiTangDan();

            Console.WriteLine("\n3. Tìm kiếm sinh viên mã \"SV02\":");
            SinhVien? sv = bst.TimKiem("SV02");
            if (sv != null)
                Console.WriteLine($"-> Tìm thấy: Mã SV: {sv.MaSV} | Tên: {sv.TenSV} | ĐTB: {sv.DiemTB:F2}");

            Console.WriteLine("\n4. Xóa sinh viên mã \"SV03\" khỏi cây BST:");
            bst.Xoa("SV03");
            bst.HienThiTangDan();
        }

        static void MenuBai1(QuanLyDanhBa ql)
        {
            while (true)
            {
                Console.WriteLine("\n BÀI TẬP 1: QUẢN LÝ DANH BẠ ");
                Console.WriteLine("1. Hiển thị danh bạ");
                Console.WriteLine("2. Nhập danh sách người dùng mới (hoặc khôi phục mẫu)");
                Console.WriteLine("3. Tìm kiếm tuần tự (theo tên hoặc SĐT)");
                Console.WriteLine("4. Sắp xếp danh bạ theo tên A -> Z");
                Console.WriteLine("5. Tìm kiếm nhị phân theo tên chính xác");
                Console.WriteLine("6. Thêm người dùng mới");
                Console.WriteLine("7. Xóa người dùng theo tên");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng (0 -> 7): ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ql.HienThiDanhSach();
                        break;
                    case "2":
                        Console.Write("1. Nhập mới | 2. Khôi phục dữ liệu mẫu: ");
                        string? sub = Console.ReadLine();
                        if (sub == "1") ql.NhapDanhSach();
                        else if (sub == "2")
                        {
                            ql.TaoDuLieuMau();
                            Console.WriteLine("Đã khôi phục danh bạ mẫu!");
                        }
                        break;
                    case "3":
                        Console.Write("Nhập tên hoặc SĐT cần tìm: ");
                        ql.TimKiemTuanTu(Console.ReadLine() ?? "");
                        break;
                    case "4":
                        ql.SapXepTheoTen();
                        Console.WriteLine("-> Đã sắp xếp danh bạ theo tên:");
                        ql.HienThiDanhSach();
                        break;
                    case "5":
                        Console.Write("Nhập chính xác họ tên cần tìm: ");
                        string tenTim = Console.ReadLine() ?? "";
                        int idx = ql.TimKiemNhiPhanTheoTen(tenTim);
                        if (idx != -1)
                            Console.WriteLine($"-> Tìm thấy tại vị trí {idx + 1} (sau khi sắp xếp): {ql.DanhBa[idx].Ten} - SĐT: {ql.DanhBa[idx].SoDienThoai}");
                        else
                            Console.WriteLine("-> Không tìm thấy người dùng này!");
                        break;
                    case "6":
                        Console.Write("Nhập tên người dùng: ");
                        string tenThem = Console.ReadLine() ?? "";
                        Console.Write("Nhập số điện thoại: ");
                        string sdtThem = Console.ReadLine() ?? "";
                        ql.ThemNguoiDung(tenThem, sdtThem);
                        Console.WriteLine("-> Đã thêm vào danh bạ!");
                        break;
                    case "7":
                        Console.Write("Nhập chính xác tên người dùng cần xóa: ");
                        if (ql.XoaNguoiDung(Console.ReadLine() ?? ""))
                            Console.WriteLine("-> Đã xóa thành công!");
                        else
                            Console.WriteLine("-> Không tìm thấy tên cần xóa!");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static void MenuBai2(CayBSTSinhVien bst)
        {
            while (true)
            {
                Console.WriteLine("\n BÀI TẬP 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST ");
                Console.WriteLine("1. Hiển thị danh sách sinh viên (tăng dần theo Mã SV)");
                Console.WriteLine("2. Thêm sinh viên mới vào cây BST");
                Console.WriteLine("3. Tìm kiếm sinh viên theo Mã SV");
                Console.WriteLine("4. Xóa sinh viên khỏi cây theo Mã SV");
                Console.WriteLine("5. Khôi phục dữ liệu cây mẫu");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng (0 -> 5): ");

                switch (Console.ReadLine())
                {
                    case "1":
                        bst.HienThiTangDan();
                        break;
                    case "2":
                        Console.Write("Nhập Mã SV: ");
                        string ma = Console.ReadLine() ?? "";
                        Console.Write("Nhập Tên SV: ");
                        string ten = Console.ReadLine() ?? "";
                        Console.Write("Nhập Điểm TB: ");
                        double.TryParse(Console.ReadLine(), out double dtb);
                        bst.Them(new SinhVien(ma, ten, dtb));
                        Console.WriteLine("-> Đã xử lý thêm sinh viên!");
                        break;
                    case "3":
                        Console.Write("Nhập Mã SV cần tìm: ");
                        SinhVien? sv = bst.TimKiem(Console.ReadLine() ?? "");
                        if (sv != null)
                            Console.WriteLine($"-> Tìm thấy: Mã SV: {sv.MaSV} | Tên: {sv.TenSV} | ĐTB: {sv.DiemTB:F2}");
                        else
                            Console.WriteLine("-> Không tìm thấy sinh viên có mã này!");
                        break;
                    case "4":
                        Console.Write("Nhập Mã SV cần xóa: ");
                        string maXoa = Console.ReadLine() ?? "";
                        if (bst.TimKiem(maXoa) != null)
                        {
                            bst.Xoa(maXoa);
                            Console.WriteLine("-> Đã xóa sinh viên khỏi cây BST!");
                        }
                        else
                            Console.WriteLine("-> Không tìm thấy Mã SV để xóa!");
                        break;
                    case "5":
                        bst.TaoDuLieuMau();
                        Console.WriteLine("-> Đã khôi phục cây BST mẫu!");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static void ChayMenu()
        {
            QuanLyDanhBa qlDanhBa = new QuanLyDanhBa();
            qlDanhBa.TaoDuLieuMau();
            CayBSTSinhVien caySV = new CayBSTSinhVien();
            caySV.TaoDuLieuMau();

            while (true)
            {
                Console.WriteLine("\n BUỔI 06: THUẬT TOÁN TÌM KIẾM ");
                Console.WriteLine("1. Bài tập 1: Quản lý danh bạ (Tìm kiếm tuần tự & Tìm kiếm nhị phân)");
                Console.WriteLine("2. Bài tập 2: Quản lý sinh viên bằng Cây nhị phân tìm kiếm (BST)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài tập (0 -> 2): ");

                switch (Console.ReadLine())
                {
                    case "1":
                        MenuBai1(qlDanhBa);
                        break;
                    case "2":
                        MenuBai2(caySV);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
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
