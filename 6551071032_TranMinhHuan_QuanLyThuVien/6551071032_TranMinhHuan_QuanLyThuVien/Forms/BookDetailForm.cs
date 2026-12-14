using System;
using System.Collections.Generic;
using System.Windows.Forms;
using _6551071032_TranMinhHuan_QuanLyThuVien.Models;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    public partial class BookDetailForm : Form
    {
        private readonly HashSet<string> _existingIds = new(StringComparer.OrdinalIgnoreCase);
        private readonly bool _isEditMode;
        private readonly int _borrowedCount;

        public Book? ResultBook { get; private set; }

        public BookDetailForm()
        {
            InitializeComponent();
            numPublishYear.Value = Math.Clamp(DateTime.Now.Year, (int)numPublishYear.Minimum, (int)numPublishYear.Maximum);
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
        }

        public BookDetailForm(IEnumerable<string> existingIds, Book? bookToEdit = null, string? suggestedId = null)
            : this()
        {
            foreach (string id in existingIds)
            {
                _existingIds.Add(id.Trim());
            }

            if (bookToEdit != null)
            {
                _isEditMode = true;
                _borrowedCount = Math.Max(0, bookToEdit.TotalQuantity - bookToEdit.AvailableQuantity);

                Text = "Chỉnh sửa thông tin sách";
                lblHeader.Text = "CHỈNH SỬA THÔNG TIN SÁCH";

                txtId.Text = bookToEdit.Id;
                txtId.ReadOnly = true;
                txtId.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);

                txtTitle.Text = bookToEdit.Title;
                txtAuthor.Text = bookToEdit.Author;
                cboCategory.Text = bookToEdit.Category;
                numPublishYear.Value = Math.Clamp(bookToEdit.PublishYear, (int)numPublishYear.Minimum, (int)numPublishYear.Maximum);

                int minQuantity = Math.Max(1, _borrowedCount);
                numTotalQuantity.Minimum = minQuantity;
                numTotalQuantity.Value = Math.Clamp(bookToEdit.TotalQuantity, minQuantity, (int)numTotalQuantity.Maximum);

                lblBorrowHint.Text = _borrowedCount > 0
                    ? $"Đang cho mượn: {_borrowedCount} cuốn (tổng số lượng tối thiểu: {minQuantity})."
                    : "Hiện chưa có độc giả nào mượn cuốn sách này.";
            }
            else
            {
                _isEditMode = false;
                Text = "Thêm sách mới";
                lblHeader.Text = "THÊM SÁCH MỚI";

                if (!string.IsNullOrWhiteSpace(suggestedId))
                {
                    txtId.Text = suggestedId;
                }
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = cboCategory.Text.Trim();
            int publishYear = (int)numPublishYear.Value;
            int totalQuantity = (int)numTotalQuantity.Value;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Vui lòng nhập mã sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            if (!_isEditMode && _existingIds.Contains(id))
            {
                MessageBox.Show($"Mã sách \"{id}\" đã tồn tại. Vui lòng chọn mã khác.", "Trùng mã sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                txtId.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Vui lòng nhập tên sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Vui lòng nhập tên tác giả.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập thể loại sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategory.Focus();
                return;
            }

            if (_isEditMode && totalQuantity < _borrowedCount)
            {
                MessageBox.Show(
                    $"Không thể giảm tổng số lượng xuống dưới số sách đang mượn ({_borrowedCount} cuốn).",
                    "Số lượng không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                numTotalQuantity.Focus();
                return;
            }

            ResultBook = new Book
            {
                Id = id,
                Title = title,
                Author = author,
                Category = category,
                PublishYear = publishYear,
                TotalQuantity = totalQuantity,
                AvailableQuantity = _isEditMode ? totalQuantity - _borrowedCount : totalQuantity
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
