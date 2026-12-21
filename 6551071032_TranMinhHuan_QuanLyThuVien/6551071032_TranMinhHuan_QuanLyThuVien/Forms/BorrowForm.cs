using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using _6551071032_TranMinhHuan_QuanLyThuVien.Models;
using _6551071032_TranMinhHuan_QuanLyThuVien.Services;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    public partial class BorrowForm : Form
    {
        private readonly List<Book> _books;
        private readonly List<BorrowRecord> _borrows;
        private readonly JsonStorageService _storage;
        private readonly CsvExportService _csvExporter = new();
        private List<BorrowRecord> _displayedBorrows = new();

        public BorrowForm()
            : this(new List<Book>(), new List<BorrowRecord>(), new JsonStorageService())
        {
        }

        public BorrowForm(List<Book> books, List<BorrowRecord> borrows, JsonStorageService storage)
        {
            InitializeComponent();
            _books = books;
            _borrows = borrows;
            _storage = storage;
        }

        private void BorrowForm_Load(object? sender, EventArgs e)
        {
            dtpDueDate.Value = DateTime.Today.AddDays(7);
            LoadAvailableBooks();
            LoadBorrowGrid();
        }

        private void LoadAvailableBooks()
        {
            var availableBooks = _books
                .Where(b => b.AvailableQuantity > 0)
                .OrderBy(b => b.Id)
                .ToList();

            cboBook.DataSource = null;
            cboBook.DisplayMember = nameof(Book.DisplayName);
            cboBook.ValueMember = nameof(Book.Id);
            cboBook.DataSource = availableBooks;

            btnCreateBorrow.Enabled = availableBooks.Count > 0;
        }

        private void LoadBorrowGrid()
        {
            IEnumerable<BorrowRecord> query = _borrows;

            if (chkOverdueOnly.Checked)
            {
                query = query.Where(r => r.IsOverdue);
            }
            else if (chkUnreturnedOnly.Checked)
            {
                query = query.Where(r => !r.IsReturned);
            }

            // Ưu tiên hiển thị phiếu quá hạn và chưa trả lên trước
            _displayedBorrows = query
                .OrderBy(r => r.IsReturned)
                .ThenByDescending(r => r.IsOverdue)
                .ThenByDescending(r => r.BorrowDate)
                .ToList();

            dgvBorrows.Rows.Clear();
            foreach (var record in _displayedBorrows)
            {
                decimal fine = record.CalculatedFine;
                int rowIndex = dgvBorrows.Rows.Add(
                    record.Id,
                    record.BookId,
                    record.BookTitle,
                    record.BorrowerName,
                    record.PhoneNumber,
                    record.BorrowDate.ToString("dd/MM/yyyy"),
                    record.DueDate.ToString("dd/MM/yyyy"),
                    record.ReturnDate?.ToString("dd/MM/yyyy") ?? "-",
                    record.Status,
                    record.OverdueDays > 0 ? $"{record.OverdueDays} ngày" : "-",
                    fine > 0 ? $"{fine:N0} đ" : "-"
                );

                var row = dgvBorrows.Rows[rowIndex];
                row.Tag = record;

                if (record.IsOverdue)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    row.Cells["colStatus"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    row.Cells["colFineAmount"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (record.IsReturned)
                {
                    row.Cells["colStatus"].Style.ForeColor = Color.FromArgb(21, 128, 61);
                    row.Cells["colStatus"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    if (fine > 0)
                    {
                        row.Cells["colFineAmount"].Style.ForeColor = Color.FromArgb(185, 28, 28);
                        row.Cells["colFineAmount"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                }
                else
                {
                    row.Cells["colStatus"].Style.ForeColor = Color.FromArgb(180, 83, 9);
                    row.Cells["colStatus"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }

            int borrowingCount = _borrows.Count(r => !r.IsReturned);
            int overdueCount = _borrows.Count(r => r.IsOverdue);
            decimal displayedFine = _displayedBorrows.Sum(r => r.CalculatedFine);
            lblSummary.Text = $"Hiển thị: {_displayedBorrows.Count} phiếu  |  Đang mượn: {borrowingCount}  |  Quá hạn: {overdueCount}  |  Tổng phạt (mức {BorrowRecord.FinePerDay:N0} đ/ngày): {displayedFine:N0} đ";
        }

        private string GenerateNextBorrowId()
        {
            int maxNumber = 0;
            foreach (var record in _borrows)
            {
                if (record.Id.StartsWith("PM", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(record.Id[2..], out int num) &&
                    num > maxNumber)
                {
                    maxNumber = num;
                }
            }

            return $"PM{maxNumber + 1:D3}";
        }

        private void btnCreateBorrow_Click(object? sender, EventArgs e)
        {
            if (cboBook.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Hiện không còn sách nào có sẵn để cho mượn.", "Hết sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string borrowerName = txtBorrowerName.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            DateTime dueDate = dtpDueDate.Value.Date;

            if (string.IsNullOrWhiteSpace(borrowerName))
            {
                MessageBox.Show("Vui lòng nhập tên người mượn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBorrowerName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại người mượn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return;
            }

            if (dueDate < DateTime.Today)
            {
                MessageBox.Show("Ngày hẹn trả không được nhỏ hơn ngày hôm nay.", "Ngày hẹn trả không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDueDate.Focus();
                return;
            }

            if (selectedBook.AvailableQuantity <= 0)
            {
                MessageBox.Show("Cuốn sách này đã hết số lượng tồn.", "Hết sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAvailableBooks();
                return;
            }

            var newRecord = new BorrowRecord
            {
                Id = GenerateNextBorrowId(),
                BookId = selectedBook.Id,
                BookTitle = selectedBook.Title,
                BorrowerName = borrowerName,
                PhoneNumber = phoneNumber,
                BorrowDate = DateTime.Now,
                DueDate = dueDate,
                ReturnDate = null,
                IsReturned = false
            };

            selectedBook.AvailableQuantity -= 1;
            _borrows.Add(newRecord);

            _storage.SaveBooks(_books);
            _storage.SaveBorrows(_borrows);

            txtBorrowerName.Clear();
            txtPhoneNumber.Clear();
            dtpDueDate.Value = DateTime.Today.AddDays(7);

            LoadAvailableBooks();
            LoadBorrowGrid();

            MessageBox.Show(
                $"Đã lập phiếu mượn {newRecord.Id} cho \"{newRecord.BorrowerName}\".",
                "Lập phiếu thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnReturnBook_Click(object? sender, EventArgs e)
        {
            if (dgvBorrows.CurrentRow?.Tag is not BorrowRecord selectedRecord)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn cần xác nhận trả.", "Chưa chọn phiếu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedRecord.IsReturned)
            {
                MessageBox.Show("Phiếu mượn này đã được trả trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int overdueDays = Math.Max(0, (DateTime.Today - selectedRecord.DueDate.Date).Days);
            decimal fineAmount = overdueDays * BorrowRecord.FinePerDay;

            string confirmMessage = $"Xác nhận độc giả \"{selectedRecord.BorrowerName}\" đã trả sách \"{selectedRecord.BookTitle}\" (Phiếu {selectedRecord.Id})?";
            if (overdueDays > 0)
            {
                confirmMessage += $"\n\n⚠️ Phiếu đã quá hạn {overdueDays} ngày.\nTiền phạt cần thu: {fineAmount:N0} VNĐ ({BorrowRecord.FinePerDay:N0} đ/ngày).";
            }

            var confirm = MessageBox.Show(
                confirmMessage,
                "Xác nhận trả sách",
                MessageBoxButtons.YesNo,
                overdueDays > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            selectedRecord.IsReturned = true;
            selectedRecord.ReturnDate = DateTime.Now;
            selectedRecord.FineAmount = fineAmount;

            var book = _books.FirstOrDefault(b => b.Id.Equals(selectedRecord.BookId, StringComparison.OrdinalIgnoreCase));
            if (book != null)
            {
                book.AvailableQuantity = Math.Min(book.TotalQuantity, book.AvailableQuantity + 1);
            }

            _storage.SaveBooks(_books);
            _storage.SaveBorrows(_borrows);

            LoadAvailableBooks();
            LoadBorrowGrid();

            string successMessage = $"Đã xác nhận trả sách cho phiếu {selectedRecord.Id}. Số lượng tồn đã được cập nhật.";
            if (fineAmount > 0)
            {
                successMessage += $"\nĐã ghi nhận tiền phạt quá hạn: {fineAmount:N0} VNĐ ({overdueDays} ngày).";
            }

            MessageBox.Show(
                successMessage,
                "Trả sách thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            if (_displayedBorrows.Count == 0)
            {
                MessageBox.Show("Không có phiếu mượn nào để xuất file CSV.", "Danh sách trống", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Xuất danh sách phiếu mượn – trả ra file CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"DanhSachMuonTra_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _csvExporter.ExportBorrows(saveDialog.FileName, _displayedBorrows);
                MessageBox.Show(
                    $"Đã xuất {_displayedBorrows.Count} phiếu mượn – trả ra file:\n{saveDialog.FileName}",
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

        private void FilterChanged(object? sender, EventArgs e)
        {
            LoadBorrowGrid();
        }
    }
}
