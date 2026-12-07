using System.Drawing;
using System.Windows.Forms;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    partial class BookDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeader = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPublishYear = new Label();
            numPublishYear = new NumericUpDown();
            lblTotalQuantity = new Label();
            numTotalQuantity = new NumericUpDown();
            lblBorrowHint = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTotalQuantity).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 58, 138);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(480, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(22, 15);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(165, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "THÊM SÁCH MỚI";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblId.ForeColor = Color.FromArgb(51, 65, 85);
            lblId.Location = new Point(24, 78);
            lblId.Name = "lblId";
            lblId.Size = new Size(71, 17);
            lblId.TabIndex = 1;
            lblId.Text = "Mã sách *";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(150, 74);
            txtId.MaxLength = 20;
            txtId.Name = "txtId";
            txtId.Size = new Size(300, 25);
            txtId.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblTitle.Location = new Point(24, 120);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(73, 17);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Tên sách *";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.Location = new Point(150, 116);
            txtTitle.MaxLength = 150;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 25);
            txtTitle.TabIndex = 4;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAuthor.ForeColor = Color.FromArgb(51, 65, 85);
            lblAuthor.Location = new Point(24, 162);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(64, 17);
            lblAuthor.TabIndex = 5;
            lblAuthor.Text = "Tác giả *";
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 10F);
            txtAuthor.Location = new Point(150, 158);
            txtAuthor.MaxLength = 100;
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(300, 25);
            txtAuthor.TabIndex = 6;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(51, 65, 85);
            lblCategory.Location = new Point(24, 204);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(70, 17);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Thể loại *";
            // 
            // cboCategory
            // 
            cboCategory.Font = new Font("Segoe UI", 10F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Văn học",
                "Kinh tế",
                "Kỹ năng sống",
                "Khoa học",
                "Lịch sử",
                "Ngoại ngữ",
                "Khác"
            });
            cboCategory.Location = new Point(150, 200);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(300, 25);
            cboCategory.TabIndex = 8;
            // 
            // lblPublishYear
            // 
            lblPublishYear.AutoSize = true;
            lblPublishYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPublishYear.ForeColor = Color.FromArgb(51, 65, 85);
            lblPublishYear.Location = new Point(24, 246);
            lblPublishYear.Name = "lblPublishYear";
            lblPublishYear.Size = new Size(99, 17);
            lblPublishYear.TabIndex = 9;
            lblPublishYear.Text = "Năm xuất bản";
            // 
            // numPublishYear
            // 
            numPublishYear.Font = new Font("Segoe UI", 10F);
            numPublishYear.Location = new Point(150, 242);
            numPublishYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numPublishYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numPublishYear.Name = "numPublishYear";
            numPublishYear.Size = new Size(130, 25);
            numPublishYear.TabIndex = 10;
            numPublishYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblTotalQuantity
            // 
            lblTotalQuantity.AutoSize = true;
            lblTotalQuantity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalQuantity.ForeColor = Color.FromArgb(51, 65, 85);
            lblTotalQuantity.Location = new Point(24, 288);
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(99, 17);
            lblTotalQuantity.TabIndex = 11;
            lblTotalQuantity.Text = "Tổng số lượng";
            // 
            // numTotalQuantity
            // 
            numTotalQuantity.Font = new Font("Segoe UI", 10F);
            numTotalQuantity.Location = new Point(150, 284);
            numTotalQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTotalQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTotalQuantity.Name = "numTotalQuantity";
            numTotalQuantity.Size = new Size(130, 25);
            numTotalQuantity.TabIndex = 12;
            numTotalQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblBorrowHint
            // 
            lblBorrowHint.AutoSize = true;
            lblBorrowHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblBorrowHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblBorrowHint.Location = new Point(150, 316);
            lblBorrowHint.Name = "lblBorrowHint";
            lblBorrowHint.Size = new Size(218, 15);
            lblBorrowHint.TabIndex = 13;
            lblBorrowHint.Text = "Số lượng còn lại mặc định bằng tổng số lượng.";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(242, 352);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 36);
            btnSave.TabIndex = 14;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(226, 232, 240);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(350, 352);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // BookDetailForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnCancel;
            ClientSize = new Size(480, 408);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblBorrowHint);
            Controls.Add(numTotalQuantity);
            Controls.Add(lblTotalQuantity);
            Controls.Add(numPublishYear);
            Controls.Add(lblPublishYear);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông tin sách";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTotalQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblHeader = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblTitle = null!;
        private TextBox txtTitle = null!;
        private Label lblAuthor = null!;
        private TextBox txtAuthor = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblPublishYear = null!;
        private NumericUpDown numPublishYear = null!;
        private Label lblTotalQuantity = null!;
        private NumericUpDown numTotalQuantity = null!;
        private Label lblBorrowHint = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
    }
}
