using System.Text.Json.Serialization;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Models
{
    public class Book
    {
        public string Id { get; set; } = string.Empty;          // Mã sách (VD: S001)
        public string Title { get; set; } = string.Empty;       // Tên sách
        public string Author { get; set; } = string.Empty;      // Tác giả
        public string Category { get; set; } = string.Empty;    // Thể loại
        public int PublishYear { get; set; }                    // Năm xuất bản
        public int TotalQuantity { get; set; }                  // Tổng số lượng
        public int AvailableQuantity { get; set; }              // Số lượng còn lại

        [JsonIgnore]
        public bool IsAvailable => AvailableQuantity > 0;

        [JsonIgnore]
        public string Status => IsAvailable ? "Còn sách" : "Hết sách";

        [JsonIgnore]
        public string DisplayName => $"{Id} - {Title} (Còn: {AvailableQuantity})";
    }
}
