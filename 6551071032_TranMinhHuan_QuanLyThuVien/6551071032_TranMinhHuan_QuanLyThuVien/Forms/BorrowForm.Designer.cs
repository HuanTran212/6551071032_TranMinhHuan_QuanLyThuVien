using System.Drawing;
using System.Windows.Forms;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    partial class BorrowForm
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingStyle = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpCreateBorrow = new GroupBox();
            lblBook = new Label();
            cboBook = new ComboBox();
            lblBorrowerName = new Label();
            txtBorrowerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            btnCreateBorrow = new Button();
            grpBorrowList = new GroupBox();
            pnlFilterBar = new Panel();
            chkUnreturnedOnly = new CheckBox();
            chkOverdueOnly = new CheckBox();
            lblSummary = new Label();
            btnReturnBook = new Button();
            dgvBorrows = new DataGridView();
            colBorrowId = new DataGridViewTextBoxColumn();
            colBookId = new DataGridViewTextBoxColumn();
            colBookTitle = new DataGridViewTextBoxColumn();
            colBorrowerName = new DataGridViewTextBoxColumn();
            colPhoneNumber = new DataGridViewTextBoxColumn();
            colBorrowDate = new DataGridViewTextBoxColumn();
            colDueDate = new DataGridViewTextBoxColumn();
            colReturnDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            grpCreateBorrow.SuspendLayout();
            grpBorrowList.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(6, 95, 70);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(20, 14);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(272, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "QUẢN LÝ MƯỢN – TRẢ SÁCH";
            // 
            // grpCreateBorrow
            // 
            grpCreateBorrow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCreateBorrow.BackColor = Color.White;
            grpCreateBorrow.Controls.Add(btnCreateBorrow);
            grpCreateBorrow.Controls.Add(dtpDueDate);
            grpCreateBorrow.Controls.Add(lblDueDate);
            grpCreateBorrow.Controls.Add(txtPhoneNumber);
            grpCreateBorrow.Controls.Add(lblPhoneNumber);
            grpCreateBorrow.Controls.Add(txtBorrowerName);
            grpCreateBorrow.Controls.Add(lblBorrowerName);
            grpCreateBorrow.Controls.Add(cboBook);
            grpCreateBorrow.Controls.Add(lblBook);
            grpCreateBorrow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCreateBorrow.ForeColor = Color.FromArgb(30, 41, 59);
            grpCreateBorrow.Location = new Point(16, 68);
            grpCreateBorrow.Name = "grpCreateBorrow";
            grpCreateBorrow.Size = new Size(952, 134);
            grpCreateBorrow.TabIndex = 1;
            grpCreateBorrow.TabStop = false;
            grpCreateBorrow.Text = "Lập phiếu mượn mới";
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBook.Location = new Point(16, 34);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(73, 17);
            lblBook.TabIndex = 0;
            lblBook.Text = "Chọn sách:";
            // 
            // cboBook
            // 
            cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBook.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboBook.FormattingEnabled = true;
            cboBook.Location = new Point(112, 30);
            cboBook.Name = "cboBook";
            cboBook.Size = new Size(360, 25);
            cboBook.TabIndex = 1;
            // 
            // lblBorrowerName
            // 
            lblBorrowerName.AutoSize = true;
            lblBorrowerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBorrowerName.Location = new Point(496, 34);
            lblBorrowerName.Name = "lblBorrowerName";
            lblBorrowerName.Size = new Size(88, 17);
            lblBorrowerName.TabIndex = 2;
            lblBorrowerName.Text = "Người mượn:";
            // 
            // txtBorrowerName
            // 
            txtBorrowerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBorrowerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtBorrowerName.Location = new Point(596, 30);
            txtBorrowerName.MaxLength = 100;
            txtBorrowerName.Name = "txtBorrowerName";
            txtBorrowerName.Size = new Size(336, 25);
            txtBorrowerName.TabIndex = 3;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPhoneNumber.Location = new Point(16, 82);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(89, 17);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Số điện thoại:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtPhoneNumber.Location = new Point(112, 78);
            txtPhoneNumber.MaxLength = 20;
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(210, 25);
            txtPhoneNumber.TabIndex = 5;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDueDate.Location = new Point(352, 82);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(87, 17);
            lblDueDate.TabIndex = 6;
            lblDueDate.Text = "Ngày hẹn trả:";
            // 
            // dtpDueDate
            // 
            dtpDueDate.CustomFormat = "dd/MM/yyyy";
            dtpDueDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpDueDate.Format = DateTimePickerFormat.Custom;
            dtpDueDate.Location = new Point(448, 78);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(165, 25);
            dtpDueDate.TabIndex = 7;
            // 
            // btnCreateBorrow
            // 
            btnCreateBorrow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateBorrow.BackColor = Color.FromArgb(37, 99, 235);
            btnCreateBorrow.Cursor = Cursors.Hand;
            btnCreateBorrow.FlatAppearance.BorderSize = 0;
            btnCreateBorrow.FlatStyle = FlatStyle.Flat;
            btnCreateBorrow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCreateBorrow.ForeColor = Color.White;
            btnCreateBorrow.Location = new Point(748, 72);
            btnCreateBorrow.Name = "btnCreateBorrow";
            btnCreateBorrow.Size = new Size(184, 38);
            btnCreateBorrow.TabIndex = 8;
            btnCreateBorrow.Text = "+ Lập phiếu mượn";
            btnCreateBorrow.UseVisualStyleBackColor = false;
            btnCreateBorrow.Click += btnCreateBorrow_Click;
            // 
            // grpBorrowList
            // 
            grpBorrowList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpBorrowList.BackColor = Color.White;
            grpBorrowList.Controls.Add(dgvBorrows);
            grpBorrowList.Controls.Add(pnlFilterBar);
            grpBorrowList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBorrowList.ForeColor = Color.FromArgb(30, 41, 59);
            grpBorrowList.Location = new Point(16, 214);
            grpBorrowList.Name = "grpBorrowList";
            grpBorrowList.Padding = new Padding(12, 8, 12, 12);
            grpBorrowList.Size = new Size(952, 398);
            grpBorrowList.TabIndex = 2;
            grpBorrowList.TabStop = false;
            grpBorrowList.Text = "Danh sách phiếu mượn – trả";
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Controls.Add(btnReturnBook);
            pnlFilterBar.Controls.Add(lblSummary);
            pnlFilterBar.Controls.Add(chkOverdueOnly);
            pnlFilterBar.Controls.Add(chkUnreturnedOnly);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(12, 25);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(928, 46);
            pnlFilterBar.TabIndex = 0;
            // 
            // chkUnreturnedOnly
            // 
            chkUnreturnedOnly.AutoSize = true;
            chkUnreturnedOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkUnreturnedOnly.Location = new Point(4, 12);
            chkUnreturnedOnly.Name = "chkUnreturnedOnly";
            chkUnreturnedOnly.Size = new Size(165, 21);
            chkUnreturnedOnly.TabIndex = 0;
            chkUnreturnedOnly.Text = "Chỉ hiện phiếu chưa trả";
            chkUnreturnedOnly.UseVisualStyleBackColor = true;
            chkUnreturnedOnly.CheckedChanged += FilterChanged;
            // 
            // chkOverdueOnly
            // 
            chkOverdueOnly.AutoSize = true;
            chkOverdueOnly.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkOverdueOnly.ForeColor = Color.FromArgb(185, 28, 28);
            chkOverdueOnly.Location = new Point(188, 12);
            chkOverdueOnly.Name = "chkOverdueOnly";
            chkOverdueOnly.Size = new Size(167, 21);
            chkOverdueOnly.TabIndex = 1;
            chkOverdueOnly.Text = "Chỉ hiện phiếu quá hạn";
            chkOverdueOnly.UseVisualStyleBackColor = true;
            chkOverdueOnly.CheckedChanged += FilterChanged;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblSummary.Location = new Point(375, 14);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(154, 15);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Đang hiển thị: 0 phiếu";
            // 
            // btnReturnBook
            // 
            btnReturnBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturnBook.BackColor = Color.FromArgb(5, 150, 105);
            btnReturnBook.Cursor = Cursors.Hand;
            btnReturnBook.FlatAppearance.BorderSize = 0;
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            btnReturnBook.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReturnBook.ForeColor = Color.White;
            btnReturnBook.Location = new Point(740, 4);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(184, 36);
            btnReturnBook.TabIndex = 3;
            btnReturnBook.Text = "Xác nhận trả sách";
            btnReturnBook.UseVisualStyleBackColor = false;
            btnReturnBook.Click += btnReturnBook_Click;
            // 
            // dgvBorrows
            // 
            dgvBorrows.AllowUserToAddRows = false;
            dgvBorrows.AllowUserToDeleteRows = false;
            dgvBorrows.AllowUserToResizeRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvBorrows.AlternatingRowsDefaultCellStyle = alternatingStyle;
            dgvBorrows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrows.BackgroundColor = Color.White;
            dgvBorrows.BorderStyle = BorderStyle.FixedSingle;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(30, 41, 59);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            headerStyle.SelectionForeColor = Color.White;
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvBorrows.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvBorrows.ColumnHeadersHeight = 36;
            dgvBorrows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorrows.Columns.AddRange(new DataGridViewColumn[]
            {
                colBorrowId,
                colBookId,
                colBookTitle,
                colBorrowerName,
                colPhoneNumber,
                colBorrowDate,
                colDueDate,
                colReturnDate,
                colStatus
            });
            dgvBorrows.Dock = DockStyle.Fill;
            dgvBorrows.EnableHeadersVisualStyles = false;
            dgvBorrows.GridColor = Color.FromArgb(226, 232, 240);
            dgvBorrows.Location = new Point(12, 71);
            dgvBorrows.MultiSelect = false;
            dgvBorrows.Name = "dgvBorrows";
            dgvBorrows.ReadOnly = true;
            dgvBorrows.RowHeadersVisible = false;
            dgvBorrows.RowTemplate.Height = 32;
            dgvBorrows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrows.Size = new Size(928, 315);
            dgvBorrows.TabIndex = 1;
            // 
            // colBorrowId
            // 
            colBorrowId.FillWeight = 65F;
            colBorrowId.HeaderText = "Mã phiếu";
            colBorrowId.Name = "colBorrowId";
            colBorrowId.ReadOnly = true;
            // 
            // colBookId
            // 
            colBookId.FillWeight = 60F;
            colBookId.HeaderText = "Mã sách";
            colBookId.Name = "colBookId";
            colBookId.ReadOnly = true;
            // 
            // colBookTitle
            // 
            colBookTitle.FillWeight = 165F;
            colBookTitle.HeaderText = "Tên sách";
            colBookTitle.Name = "colBookTitle";
            colBookTitle.ReadOnly = true;
            // 
            // colBorrowerName
            // 
            colBorrowerName.FillWeight = 130F;
            colBorrowerName.HeaderText = "Người mượn";
            colBorrowerName.Name = "colBorrowerName";
            colBorrowerName.ReadOnly = true;
            // 
            // colPhoneNumber
            // 
            colPhoneNumber.FillWeight = 90F;
            colPhoneNumber.HeaderText = "SĐT";
            colPhoneNumber.Name = "colPhoneNumber";
            colPhoneNumber.ReadOnly = true;
            // 
            // colBorrowDate
            // 
            colBorrowDate.FillWeight = 85F;
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.ReadOnly = true;
            // 
            // colDueDate
            // 
            colDueDate.FillWeight = 85F;
            colDueDate.HeaderText = "Hạn trả";
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            // 
            // colReturnDate
            // 
            colReturnDate.FillWeight = 85F;
            colReturnDate.HeaderText = "Ngày trả";
            colReturnDate.Name = "colReturnDate";
            colReturnDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 85F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // BorrowForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(984, 628);
            Controls.Add(grpBorrowList);
            Controls.Add(grpCreateBorrow);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(920, 560);
            Name = "BorrowForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý mượn – trả sách";
            Load += BorrowForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpCreateBorrow.ResumeLayout(false);
            grpCreateBorrow.PerformLayout();
            grpBorrowList.ResumeLayout(false);
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblHeader = null!;
        private GroupBox grpCreateBorrow = null!;
        private Label lblBook = null!;
        private ComboBox cboBook = null!;
        private Label lblBorrowerName = null!;
        private TextBox txtBorrowerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblDueDate = null!;
        private DateTimePicker dtpDueDate = null!;
        private Button btnCreateBorrow = null!;
        private GroupBox grpBorrowList = null!;
        private Panel pnlFilterBar = null!;
        private CheckBox chkUnreturnedOnly = null!;
        private CheckBox chkOverdueOnly = null!;
        private Label lblSummary = null!;
        private Button btnReturnBook = null!;
        private DataGridView dgvBorrows = null!;
        private DataGridViewTextBoxColumn colBorrowId = null!;
        private DataGridViewTextBoxColumn colBookId = null!;
        private DataGridViewTextBoxColumn colBookTitle = null!;
        private DataGridViewTextBoxColumn colBorrowerName = null!;
        private DataGridViewTextBoxColumn colPhoneNumber = null!;
        private DataGridViewTextBoxColumn colBorrowDate = null!;
        private DataGridViewTextBoxColumn colDueDate = null!;
        private DataGridViewTextBoxColumn colReturnDate = null!;
        private DataGridViewTextBoxColumn colStatus = null!;
    }
}
