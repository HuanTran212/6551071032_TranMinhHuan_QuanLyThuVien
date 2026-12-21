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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpCreateBorrow = new GroupBox();
            btnCreateBorrow = new Button();
            dtpDueDate = new DateTimePicker();
            lblDueDate = new Label();
            txtPhoneNumber = new TextBox();
            lblPhoneNumber = new Label();
            txtBorrowerName = new TextBox();
            lblBorrowerName = new Label();
            cboBook = new ComboBox();
            lblBook = new Label();
            grpBorrowList = new GroupBox();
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
            colOverdueDays = new DataGridViewTextBoxColumn();
            colFineAmount = new DataGridViewTextBoxColumn();
            pnlFilterBar = new Panel();
            btnExportCsv = new Button();
            btnReturnBook = new Button();
            lblSummary = new Label();
            chkOverdueOnly = new CheckBox();
            chkUnreturnedOnly = new CheckBox();
            pnlHeader.SuspendLayout();
            grpCreateBorrow.SuspendLayout();
            grpBorrowList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).BeginInit();
            pnlFilterBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(6, 95, 70);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1125, 75);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(23, 19);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(330, 31);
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
            grpCreateBorrow.Location = new Point(18, 91);
            grpCreateBorrow.Margin = new Padding(3, 4, 3, 4);
            grpCreateBorrow.Name = "grpCreateBorrow";
            grpCreateBorrow.Padding = new Padding(3, 4, 3, 4);
            grpCreateBorrow.Size = new Size(1088, 179);
            grpCreateBorrow.TabIndex = 1;
            grpCreateBorrow.TabStop = false;
            grpCreateBorrow.Text = "Lập phiếu mượn mới";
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
            btnCreateBorrow.Location = new Point(855, 96);
            btnCreateBorrow.Margin = new Padding(3, 4, 3, 4);
            btnCreateBorrow.Name = "btnCreateBorrow";
            btnCreateBorrow.Size = new Size(210, 51);
            btnCreateBorrow.TabIndex = 8;
            btnCreateBorrow.Text = "+ Lập phiếu mượn";
            btnCreateBorrow.UseVisualStyleBackColor = false;
            btnCreateBorrow.Click += btnCreateBorrow_Click;
            // 
            // dtpDueDate
            // 
            dtpDueDate.CustomFormat = "dd/MM/yyyy";
            dtpDueDate.Font = new Font("Segoe UI", 9.5F);
            dtpDueDate.Format = DateTimePickerFormat.Custom;
            dtpDueDate.Location = new Point(512, 104);
            dtpDueDate.Margin = new Padding(3, 4, 3, 4);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(188, 29);
            dtpDueDate.TabIndex = 7;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 9.5F);
            lblDueDate.Location = new Point(402, 109);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(103, 21);
            lblDueDate.TabIndex = 6;
            lblDueDate.Text = "Ngày hẹn trả:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Font = new Font("Segoe UI", 9.5F);
            txtPhoneNumber.Location = new Point(128, 104);
            txtPhoneNumber.Margin = new Padding(3, 4, 3, 4);
            txtPhoneNumber.MaxLength = 20;
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(239, 29);
            txtPhoneNumber.TabIndex = 5;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 9.5F);
            lblPhoneNumber.Location = new Point(18, 109);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(104, 21);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Số điện thoại:";
            // 
            // txtBorrowerName
            // 
            txtBorrowerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBorrowerName.Font = new Font("Segoe UI", 9.5F);
            txtBorrowerName.Location = new Point(681, 40);
            txtBorrowerName.Margin = new Padding(3, 4, 3, 4);
            txtBorrowerName.MaxLength = 100;
            txtBorrowerName.Name = "txtBorrowerName";
            txtBorrowerName.Size = new Size(383, 29);
            txtBorrowerName.TabIndex = 3;
            // 
            // lblBorrowerName
            // 
            lblBorrowerName.AutoSize = true;
            lblBorrowerName.Font = new Font("Segoe UI", 9.5F);
            lblBorrowerName.Location = new Point(567, 45);
            lblBorrowerName.Name = "lblBorrowerName";
            lblBorrowerName.Size = new Size(103, 21);
            lblBorrowerName.TabIndex = 2;
            lblBorrowerName.Text = "Người mượn:";
            // 
            // cboBook
            // 
            cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBook.Font = new Font("Segoe UI", 9.5F);
            cboBook.FormattingEnabled = true;
            cboBook.Location = new Point(128, 40);
            cboBook.Margin = new Padding(3, 4, 3, 4);
            cboBook.Name = "cboBook";
            cboBook.Size = new Size(411, 29);
            cboBook.TabIndex = 1;
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Font = new Font("Segoe UI", 9.5F);
            lblBook.Location = new Point(18, 45);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(85, 21);
            lblBook.TabIndex = 0;
            lblBook.Text = "Chọn sách:";
            // 
            // grpBorrowList
            // 
            grpBorrowList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpBorrowList.BackColor = Color.White;
            grpBorrowList.Controls.Add(dgvBorrows);
            grpBorrowList.Controls.Add(pnlFilterBar);
            grpBorrowList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBorrowList.ForeColor = Color.FromArgb(30, 41, 59);
            grpBorrowList.Location = new Point(18, 285);
            grpBorrowList.Margin = new Padding(3, 4, 3, 4);
            grpBorrowList.Name = "grpBorrowList";
            grpBorrowList.Padding = new Padding(14, 11, 14, 16);
            grpBorrowList.Size = new Size(1088, 531);
            grpBorrowList.TabIndex = 2;
            grpBorrowList.TabStop = false;
            grpBorrowList.Text = "Danh sách phiếu mượn – trả";
            // 
            // dgvBorrows
            // 
            dgvBorrows.AllowUserToAddRows = false;
            dgvBorrows.AllowUserToDeleteRows = false;
            dgvBorrows.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvBorrows.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBorrows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrows.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBorrows.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrows.ColumnHeadersHeight = 52;
            dgvBorrows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorrows.Columns.AddRange(new DataGridViewColumn[] { colBorrowId, colBookId, colBookTitle, colBorrowerName, colPhoneNumber, colBorrowDate, colDueDate, colReturnDate, colStatus, colOverdueDays, colFineAmount });
            dgvBorrows.Dock = DockStyle.Fill;
            dgvBorrows.EnableHeadersVisualStyles = false;
            dgvBorrows.GridColor = Color.FromArgb(226, 232, 240);
            dgvBorrows.Location = new Point(14, 111);
            dgvBorrows.Margin = new Padding(3, 4, 3, 4);
            dgvBorrows.MultiSelect = false;
            dgvBorrows.Name = "dgvBorrows";
            dgvBorrows.ReadOnly = true;
            dgvBorrows.RowHeadersVisible = false;
            dgvBorrows.RowHeadersWidth = 51;
            dgvBorrows.RowTemplate.Height = 32;
            dgvBorrows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrows.Size = new Size(1060, 404);
            dgvBorrows.TabIndex = 1;
            // 
            // colBorrowId
            // 
            colBorrowId.FillWeight = 65F;
            colBorrowId.HeaderText = "Mã phiếu";
            colBorrowId.MinimumWidth = 6;
            colBorrowId.Name = "colBorrowId";
            colBorrowId.ReadOnly = true;
            // 
            // colBookId
            // 
            colBookId.FillWeight = 60F;
            colBookId.HeaderText = "Mã sách";
            colBookId.MinimumWidth = 6;
            colBookId.Name = "colBookId";
            colBookId.ReadOnly = true;
            // 
            // colBookTitle
            // 
            colBookTitle.FillWeight = 165F;
            colBookTitle.HeaderText = "Tên sách";
            colBookTitle.MinimumWidth = 6;
            colBookTitle.Name = "colBookTitle";
            colBookTitle.ReadOnly = true;
            // 
            // colBorrowerName
            // 
            colBorrowerName.FillWeight = 130F;
            colBorrowerName.HeaderText = "Người mượn";
            colBorrowerName.MinimumWidth = 6;
            colBorrowerName.Name = "colBorrowerName";
            colBorrowerName.ReadOnly = true;
            // 
            // colPhoneNumber
            // 
            colPhoneNumber.FillWeight = 90F;
            colPhoneNumber.HeaderText = "SĐT";
            colPhoneNumber.MinimumWidth = 6;
            colPhoneNumber.Name = "colPhoneNumber";
            colPhoneNumber.ReadOnly = true;
            // 
            // colBorrowDate
            // 
            colBorrowDate.FillWeight = 85F;
            colBorrowDate.HeaderText = "Ngày mượn";
            colBorrowDate.MinimumWidth = 6;
            colBorrowDate.Name = "colBorrowDate";
            colBorrowDate.ReadOnly = true;
            // 
            // colDueDate
            // 
            colDueDate.FillWeight = 85F;
            colDueDate.HeaderText = "Hạn trả";
            colDueDate.MinimumWidth = 6;
            colDueDate.Name = "colDueDate";
            colDueDate.ReadOnly = true;
            // 
            // colReturnDate
            // 
            colReturnDate.FillWeight = 85F;
            colReturnDate.HeaderText = "Ngày trả";
            colReturnDate.MinimumWidth = 6;
            colReturnDate.Name = "colReturnDate";
            colReturnDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colOverdueDays
            // 
            colOverdueDays.FillWeight = 62F;
            colOverdueDays.HeaderText = "Số ngày trễ";
            colOverdueDays.MinimumWidth = 6;
            colOverdueDays.Name = "colOverdueDays";
            colOverdueDays.ReadOnly = true;
            // 
            // colFineAmount
            // 
            colFineAmount.FillWeight = 92F;
            colFineAmount.HeaderText = "Tiền phạt";
            colFineAmount.MinimumWidth = 6;
            colFineAmount.Name = "colFineAmount";
            colFineAmount.ReadOnly = true;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Controls.Add(btnExportCsv);
            pnlFilterBar.Controls.Add(btnReturnBook);
            pnlFilterBar.Controls.Add(lblSummary);
            pnlFilterBar.Controls.Add(chkOverdueOnly);
            pnlFilterBar.Controls.Add(chkUnreturnedOnly);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(14, 33);
            pnlFilterBar.Margin = new Padding(3, 4, 3, 4);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1060, 78);
            // 
            // btnExportCsv
            // 
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.BackColor = Color.FromArgb(71, 85, 105);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(705, 15);
            btnExportCsv.Margin = new Padding(3, 4, 3, 4);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(130, 48);
            btnExportCsv.TabIndex = 4;
            btnExportCsv.Text = "Xuất CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
            pnlFilterBar.TabIndex = 0;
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
            btnReturnBook.Location = new Point(845, 15);
            btnReturnBook.Margin = new Padding(3, 4, 3, 4);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(210, 48);
            btnReturnBook.TabIndex = 3;
            btnReturnBook.Text = "Xác nhận trả sách";
            btnReturnBook.UseVisualStyleBackColor = false;
            btnReturnBook.Click += btnReturnBook_Click;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblSummary.Location = new Point(5, 44);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(150, 20);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Đang hiển thị: 0 phiếu";
            // 
            // chkOverdueOnly
            // 
            chkOverdueOnly.AutoSize = true;
            chkOverdueOnly.Font = new Font("Segoe UI", 9.5F);
            chkOverdueOnly.ForeColor = Color.FromArgb(185, 28, 28);
            chkOverdueOnly.Location = new Point(215, 12);
            chkOverdueOnly.Margin = new Padding(3, 4, 3, 4);
            chkOverdueOnly.Name = "chkOverdueOnly";
            chkOverdueOnly.Size = new Size(192, 25);
            chkOverdueOnly.TabIndex = 1;
            chkOverdueOnly.Text = "Chỉ hiện phiếu quá hạn";
            chkOverdueOnly.UseVisualStyleBackColor = true;
            chkOverdueOnly.CheckedChanged += FilterChanged;
            // 
            // chkUnreturnedOnly
            // 
            chkUnreturnedOnly.AutoSize = true;
            chkUnreturnedOnly.Font = new Font("Segoe UI", 9.5F);
            chkUnreturnedOnly.Location = new Point(5, 12);
            chkUnreturnedOnly.Margin = new Padding(3, 4, 3, 4);
            chkUnreturnedOnly.Name = "chkUnreturnedOnly";
            chkUnreturnedOnly.Size = new Size(192, 25);
            chkUnreturnedOnly.TabIndex = 0;
            chkUnreturnedOnly.Text = "Chỉ hiện phiếu chưa trả";
            chkUnreturnedOnly.UseVisualStyleBackColor = true;
            chkUnreturnedOnly.CheckedChanged += FilterChanged;
            // 
            // BorrowForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1125, 837);
            Controls.Add(grpBorrowList);
            Controls.Add(grpCreateBorrow);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1049, 731);
            Name = "BorrowForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý mượn – trả sách";
            Load += BorrowForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpCreateBorrow.ResumeLayout(false);
            grpCreateBorrow.PerformLayout();
            grpBorrowList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).EndInit();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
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
        private Button btnExportCsv = null!;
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
        private DataGridViewTextBoxColumn colOverdueDays = null!;
        private DataGridViewTextBoxColumn colFineAmount = null!;
    }
}
