using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using _6551071032_TranMinhHuan_QuanLyThuVien.Models;
using _6551071032_TranMinhHuan_QuanLyThuVien.Services;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    public partial class MainForm : Form
    {
        private const string AllCategoriesText = "Tất cả thể loại";

        private readonly JsonStorageService _storage = new();
        private readonly CsvExportService _csvExporter = new();
        private List<Book> _books = new();
        private List<Book> _displayedBooks = new();
        private List<BorrowRecord> _borrows = new();
        private bool _isLoadingFilters;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            _storage.EnsureSampleData();
            _books = _storage.LoadBooks();
            _borrows = _storage.LoadBorrows();

            _isLoadingFilters = true;
            cboStatus.SelectedIndex = 0;
            _isLoadingFilters = false;

            RefreshCategoryFilter();
            RefreshBookGrid();
            UpdateStatistics();
        }

        private void RefreshCategoryFilter()
        {
            string previousSelection = cboCategory.SelectedItem?.ToString() ?? AllCategoriesText;

            var categories = _books
                .Select(b => b.Category.Trim())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            _isLoadingFilters = true;
            cboCategory.Items.Clear();
            cboCategory.Items.Add(AllCategoriesText);
            foreach (string category in categories)
            {
                cboCategory.Items.Add(category);
            }

            int index = cboCategory.Items.IndexOf(previousSelection);
            cboCategory.SelectedIndex = index >= 0 ? index : 0;
            _isLoadingFilters = false;
        }

        private void RefreshBookGrid()
        {
            string keyword = txtSearch.Text.Trim();
            string selectedCategory = cboCategory.SelectedItem?.ToString() ?? AllCategoriesText;
            int statusIndex = cboStatus.SelectedIndex; // 0: Tất cả, 1: Còn sách, 2: Hết sách

            IEnumerable<Book> query = _books;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(b =>
                    b.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            if (!selectedCategory.Equals(AllCategoriesText, StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(b => b.Category.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            if (statusIndex == 1)
            {
                query = query.Where(b => b.AvailableQuantity > 0);
            }
            else if (statusIndex == 2)
            {
                query = query.Where(b => b.AvailableQuantity <= 0);
            }

            _displayedBooks = query.OrderBy(b => b.Id).ToList();

            dgvBooks.Rows.Clear();
            foreach (var book in _displayedBooks)
            {
                int rowIndex = dgvBooks.Rows.Add(
                    book.Id,
                    book.Title,
                    book.Author,
                    book.Category,
                    book.PublishYear,
                    book.TotalQuantity,
                    book.AvailableQuantity
                );

                var row = dgvBooks.Rows[rowIndex];
                row.Tag = book;

                if (book.AvailableQuantity <= 0)
                {
                    row.Cells["colAvailableQuantity"].Style.BackColor = Color.FromArgb(254, 226, 226);
                    row.Cells["colAvailableQuantity"].Style.ForeColor = Color.FromArgb(185, 28, 28);
                    row.Cells["colAvailableQuantity"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    row.Cells["colAvailableQuantity"].Style.ForeColor = Color.FromArgb(21, 128, 61);
                    row.Cells["colAvailableQuantity"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }

        private void UpdateStatistics()
        {
            int totalTitles = _books.Count;
            int totalCopies = _books.Sum(b => b.TotalQuantity);
            int totalAvailable = _books.Sum(b => b.AvailableQuantity);
            int borrowingCount = _borrows.Count(r => !r.IsReturned);
            int overdueCount = _borrows.Count(r => r.IsOverdue);
            decimal totalUnpaidFine = _borrows.Where(r => r.IsOverdue).Sum(r => r.CalculatedFine);

            lblTotalBooks.Text = $"{totalTitles} đầu sách";
            lblTotalSub.Text = $"Tổng bản: {totalCopies}  |  Còn lại: {totalAvailable}";
            lblBorrowingCount.Text = $"{borrowingCount} cuốn";
            lblOverdueCount.Text = $"{overdueCount} phiếu";
            lblOverdueSub.Text = totalUnpaidFine > 0
                ? $"Tiền phạt dự kiến: {totalUnpaidFine:N0} đ"
                : "Phiếu đã quá ngày hẹn trả";
        }

        private string GenerateNextBookId()
        {
            int maxNumber = 0;
            foreach (var book in _books)
            {
                if (book.Id.StartsWith("S", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(book.Id[1..], out int num) &&
                    num > maxNumber)
                {
                    maxNumber = num;
                }
            }

            return $"S{maxNumber + 1:D3}";
        }

        private Book? GetSelectedBook()
        {
            return dgvBooks.CurrentRow?.Tag as Book;
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFilters)
            {
                return;
            }

            RefreshBookGrid();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var existingIds = _books.Select(b => b.Id);
            using var dialog = new BookDetailForm(existingIds, bookToEdit: null, suggestedId: GenerateNextBookId());

            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.ResultBook != null)
            {
                _books.Add(dialog.ResultBook);
                _storage.SaveBooks(_books);

                RefreshCategoryFilter();
                RefreshBookGrid();
                UpdateStatistics();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            EditSelectedBook();
        }

        private void dgvBooks_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedBook();
            }
        }

        private void EditSelectedBook()
        {
            var selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Vui lòng chọn một cuốn sách cần chỉnh sửa.", "Chưa chọn sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var existingIds = _books.Select(b => b.Id);
            using var dialog = new BookDetailForm(existingIds, bookToEdit: selectedBook);

            if (dialog.ShowDialog(this) == DialogResult.OK && dialog.ResultBook != null)
            {
                selectedBook.Title = dialog.ResultBook.Title;
                selectedBook.Author = dialog.ResultBook.Author;
                selectedBook.Category = dialog.ResultBook.Category;
                selectedBook.PublishYear = dialog.ResultBook.PublishYear;
                selectedBook.TotalQuantity = dialog.ResultBook.TotalQuantity;
                selectedBook.AvailableQuantity = dialog.ResultBook.AvailableQuantity;

                // Đồng bộ lại tên sách trên các phiếu mượn liên quan
                bool borrowsUpdated = false;
                foreach (var record in _borrows.Where(r => r.BookId.Equals(selectedBook.Id, StringComparison.OrdinalIgnoreCase)))
                {
                    if (record.BookTitle != selectedBook.Title)
                    {
                        record.BookTitle = selectedBook.Title;
                        borrowsUpdated = true;
                    }
                }

                _storage.SaveBooks(_books);
                if (borrowsUpdated)
                {
                    _storage.SaveBorrows(_borrows);
                }

                RefreshCategoryFilter();
                RefreshBookGrid();
                UpdateStatistics();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Vui lòng chọn một cuốn sách cần xóa.", "Chưa chọn sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int activeBorrows = _borrows.Count(r =>
                !r.IsReturned &&
                r.BookId.Equals(selectedBook.Id, StringComparison.OrdinalIgnoreCase));

            if (activeBorrows > 0)
            {
                MessageBox.Show(
                    $"Không thể xóa sách \"{selectedBook.Title}\" vì đang có {activeBorrows} phiếu mượn chưa trả.",
                    "Không thể xóa sách",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa cuốn sách \"{selectedBook.Title}\" (Mã: {selectedBook.Id})?",
                "Xác nhận xóa sách",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            _books.Remove(selectedBook);
            _storage.SaveBooks(_books);

            RefreshCategoryFilter();
            RefreshBookGrid();
            UpdateStatistics();
        }

        private void btnBorrowManage_Click(object? sender, EventArgs e)
        {
            using var borrowForm = new BorrowForm(_books, _borrows, _storage);
            borrowForm.ShowDialog(this);

            // Nạp lại giao diện sau khi đóng form Mượn - Trả
            RefreshBookGrid();
            UpdateStatistics();
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            if (_displayedBooks.Count == 0)
            {
                MessageBox.Show("Không có cuốn sách nào để xuất file CSV.", "Danh sách trống", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Xuất danh mục sách ra file CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"DanhSachSach_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _csvExporter.ExportBooks(saveDialog.FileName, _displayedBooks);
                MessageBox.Show(
                    $"Đã xuất {_displayedBooks.Count} đầu sách ra file:\n{saveDialog.FileName}",
                    "Xuất CSV thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể xuất file CSV.\nChi tiết: {ex.Message}",
                    "Lỗi xuất file",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
