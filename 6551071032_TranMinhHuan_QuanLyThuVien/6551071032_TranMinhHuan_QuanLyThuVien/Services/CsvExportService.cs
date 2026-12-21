using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using _6551071032_TranMinhHuan_QuanLyThuVien.Models;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Services
{
    public class CsvExportService
    {
        public void ExportBooks(string filePath, IEnumerable<Book> books)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Mã sách,Tên sách,Tác giả,Thể loại,Năm XB,Tổng số lượng,Còn lại,Trạng thái");

            foreach (var book in books)
            {
                sb.AppendLine(string.Join(",",
                    EscapeCsv(book.Id),
                    EscapeCsv(book.Title),
                    EscapeCsv(book.Author),
                    EscapeCsv(book.Category),
                    book.PublishYear.ToString(),
                    book.TotalQuantity.ToString(),
                    book.AvailableQuantity.ToString(),
                    EscapeCsv(book.Status)));
            }

            // Dùng UTF-8 có BOM để Excel hiển thị đúng tiếng Việt có dấu
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public void ExportBorrows(string filePath, IEnumerable<BorrowRecord> borrows)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Mã phiếu,Mã sách,Tên sách,Người mượn,SĐT,Ngày mượn,Hạn trả,Ngày trả,Trạng thái,Số ngày quá hạn,Tiền phạt (VNĐ)");

            foreach (var record in borrows)
            {
                sb.AppendLine(string.Join(",",
                    EscapeCsv(record.Id),
                    EscapeCsv(record.BookId),
                    EscapeCsv(record.BookTitle),
                    EscapeCsv(record.BorrowerName),
                    EscapeCsv(record.PhoneNumber),
                    record.BorrowDate.ToString("dd/MM/yyyy"),
                    record.DueDate.ToString("dd/MM/yyyy"),
                    record.ReturnDate?.ToString("dd/MM/yyyy") ?? "",
                    EscapeCsv(record.Status),
                    record.OverdueDays.ToString(),
                    record.CalculatedFine.ToString("0")));
            }

            // Dùng UTF-8 có BOM để Excel hiển thị đúng tiếng Việt có dấu
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }

            bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\r') || value.Contains('\n');
            if (!mustQuote)
            {
                return value;
            }

            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
