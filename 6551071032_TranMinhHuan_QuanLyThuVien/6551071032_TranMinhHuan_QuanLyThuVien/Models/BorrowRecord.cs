using System;
using System.Text.Json.Serialization;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Models
{
    public class BorrowRecord
    {
        public string Id { get; set; } = string.Empty;            // Mã phiếu mượn (VD: PM001)
        public string BookId { get; set; } = string.Empty;        // Mã sách được mượn
        public string BookTitle { get; set; } = string.Empty;     // Tên sách (lưu kèm để hiển thị nhanh)
        public string BorrowerName { get; set; } = string.Empty;  // Tên người mượn
        public string PhoneNumber { get; set; } = string.Empty;   // Số điện thoại người mượn
        public DateTime BorrowDate { get; set; } = DateTime.Now;  // Ngày mượn
        public DateTime DueDate { get; set; }                     // Ngày hẹn trả
        public DateTime? ReturnDate { get; set; }                 // Ngày trả thực tế (null nếu chưa trả)
        public bool IsReturned { get; set; }                      // Đã trả hay chưa

        [JsonIgnore]
        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate.Date;

        [JsonIgnore]
        public string Status => IsReturned
            ? "Đã trả"
            : (IsOverdue ? "Quá hạn" : "Đang mượn");
    }
}
