# Ứng dụng Quản Lý Thư Viện (LibraryManager)

## Thông tin sinh viên
- **Họ và tên:** [Trần Minh Huấn]
- **MSSV:** [6551071032]
- **Ngôn ngữ & Framework:** C# - WinForms (.NET 10)
- **Lưu trữ dữ liệu:** File JSON (`System.Text.Json`)

## Mô tả ngắn gọn
Ứng dụng desktop hỗ trợ thủ thư quản lý danh mục đầu sách, theo dõi số lượng tồn kho và xử lý quy trình mượn – trả sách nhanh chóng.

## Các chức năng dự kiến
1. Quản lý sách (Thêm, Sửa, Xóa thông tin đầu sách).
2. Tìm kiếm và lọc sách theo tên, tác giả, thể loại.
3. Quản lý phiếu mượn – trả sách (tự động cập nhật số lượng tồn và cảnh báo quá hạn).
4. Thống kê tổng quan số lượng sách và tình trạng mượn.

## Các màn hình chính
- `MainForm`: Hiển thị danh sách sách, thanh tìm kiếm/lọc và thống kê nhanh.
- `BookDetailForm`: Biểu mẫu thêm mới và cập nhật thông tin sách.
- `BorrowForm`: Quản lý lập phiếu mượn và xác nhận trả sách.