using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using _6551071032_TranMinhHuan_QuanLyThuVien.Models;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Services
{
    public class JsonStorageService
    {
        private readonly string _dataDirectory;
        private readonly JsonSerializerOptions _jsonOptions;

        public string BooksFilePath => Path.Combine(_dataDirectory, "books.json");
        public string BorrowsFilePath => Path.Combine(_dataDirectory, "borrows.json");
        public bool HasExistingData => File.Exists(BooksFilePath) || File.Exists(BorrowsFilePath);

        public JsonStorageService(string? dataDirectory = null)
        {
            // Mặc định lưu vào thư mục Data nằm cạnh file .exe để đóng gói không bị lỗi đường dẫn
            _dataDirectory = string.IsNullOrWhiteSpace(dataDirectory)
                ? Path.Combine(AppContext.BaseDirectory, "Data")
                : dataDirectory;

            Directory.CreateDirectory(_dataDirectory);

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public List<Book> LoadBooks() => LoadList<Book>(BooksFilePath);

        public void SaveBooks(List<Book> books) => SaveList(BooksFilePath, books);

        public List<BorrowRecord> LoadBorrows() => LoadList<BorrowRecord>(BorrowsFilePath);

        public void SaveBorrows(List<BorrowRecord> borrows) => SaveList(BorrowsFilePath, borrows);

        /// <summary>
        /// Tạo sẵn dữ liệu mẫu (5 sách và 3 phiếu mượn) trong lần chạy đầu tiên khi chưa có file JSON.
        /// </summary>
        public void EnsureSampleData()
        {
            if (HasExistingData)
            {
                return;
            }

            var sampleBooks = new List<Book>
            {
                new Book
                {
                    Id = "S001",
                    Title = "Lập trình C# căn bản",
                    Author = "Nguyễn Văn An",
                    Category = "Công nghệ thông tin",
                    PublishYear = 2023,
                    TotalQuantity = 10,
                    AvailableQuantity = 9
                },
                new Book
                {
                    Id = "S002",
                    Title = "Cấu trúc dữ liệu & Giải thuật",
                    Author = "Trần Minh Bình",
                    Category = "Công nghệ thông tin",
                    PublishYear = 2022,
                    TotalQuantity = 7,
                    AvailableQuantity = 6
                },
                new Book
                {
                    Id = "S003",
                    Title = "Đắc Nhân Tâm",
                    Author = "Dale Carnegie",
                    Category = "Kỹ năng sống",
                    PublishYear = 2021,
                    TotalQuantity = 1,
                    AvailableQuantity = 0
                },
                new Book
                {
                    Id = "S004",
                    Title = "Nhà Giả Kim",
                    Author = "Paulo Coelho",
                    Category = "Văn học",
                    PublishYear = 2020,
                    TotalQuantity = 8,
                    AvailableQuantity = 8
                },
                new Book
                {
                    Id = "S005",
                    Title = "Tư duy nhanh và chậm",
                    Author = "Daniel Kahneman",
                    Category = "Kinh tế",
                    PublishYear = 2022,
                    TotalQuantity = 6,
                    AvailableQuantity = 6
                }
            };

            var sampleBorrows = new List<BorrowRecord>
            {
                new BorrowRecord
                {
                    Id = "PM001",
                    BookId = "S001",
                    BookTitle = "Lập trình C# căn bản",
                    BorrowerName = "Nguyễn Minh Khôi",
                    PhoneNumber = "0901234567",
                    BorrowDate = DateTime.Today.AddDays(-2),
                    DueDate = DateTime.Today.AddDays(5),
                    IsReturned = false
                },
                new BorrowRecord
                {
                    Id = "PM002",
                    BookId = "S002",
                    BookTitle = "Cấu trúc dữ liệu & Giải thuật",
                    BorrowerName = "Trần Thị Lan",
                    PhoneNumber = "0912345678",
                    BorrowDate = DateTime.Today.AddDays(-10),
                    DueDate = DateTime.Today.AddDays(-3),
                    IsReturned = false
                },
                new BorrowRecord
                {
                    Id = "PM003",
                    BookId = "S003",
                    BookTitle = "Đắc Nhân Tâm",
                    BorrowerName = "Lê Hoàng Nam",
                    PhoneNumber = "0987654321",
                    BorrowDate = DateTime.Today.AddDays(-1),
                    DueDate = DateTime.Today.AddDays(6),
                    IsReturned = false
                }
            };

            SaveBooks(sampleBooks);
            SaveBorrows(sampleBorrows);
        }

        private List<T> LoadList<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }

            return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
        }

        private void SaveList<T>(string filePath, List<T> items)
        {
            Directory.CreateDirectory(_dataDirectory);
            string json = JsonSerializer.Serialize(items, _jsonOptions);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
    }
}
