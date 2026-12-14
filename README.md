# Hệ Thống Quản Lý Thư Viện (QuanLyThuVien)

## 1. Thông tin sinh viên
- **Họ và tên:** Trần Minh Huân
- **MSSV:** 6551071032
- **Công nghệ:** C# – WinForms (.NET 10)
- **Lưu trữ dữ liệu:** File JSON (`System.Text.Json`)

## 2. Mô tả ngắn gọn
Ứng dụng desktop hỗ trợ quản lý danh mục đầu sách, theo dõi số lượng tồn kho và xử lý quy trình mượn – trả sách. Dữ liệu được lưu cục bộ bằng file JSON giúp ứng dụng chạy độc lập, không cần cài đặt hệ quản trị cơ sở dữ liệu.

## 3. Các chức năng chính
1. **Quản lý đầu sách:** Thêm mới (tự động sinh mã sách), chỉnh sửa thông tin, xóa sách (có kiểm tra ràng buộc khi sách đang được mượn).
2. **Tìm kiếm & lọc nhanh:** Tìm theo mã sách, tên sách, tác giả; lọc theo thể loại và trạng thái còn/hết sách.
3. **Quản lý mượn – trả sách:** Lập phiếu mượn mới (tự động trừ số lượng còn lại), xác nhận trả sách (tự động cộng lại số lượng), lọc phiếu chưa trả và cảnh báo phiếu quá hạn.
4. **Thống kê tổng quan:** Hiển thị trực quan tổng đầu sách, tổng số bản, sách đang mượn và số phiếu quá hạn ngay trên màn hình chính.

## 4. Cấu trúc thư mục
```text
6551071032_TranMinhHuan_QuanLyThuVien/
├── Forms/
│   ├── MainForm.cs             # Màn hình chính, thống kê & quản lý sách
│   ├── BookDetailForm.cs       # Biểu mẫu thêm / chỉnh sửa thông tin sách
│   └── BorrowForm.cs           # Màn hình lập phiếu mượn & xác nhận trả sách
├── Models/
│   ├── Book.cs                 # Đối tượng sách
│   └── BorrowRecord.cs         # Đối tượng phiếu mượn - trả
├── Services/
│   └── JsonStorageService.cs   # Đọc và ghi dữ liệu ra file JSON
└── Program.cs
