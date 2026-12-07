using System.Drawing;
using System.Windows.Forms;

namespace _6551071032_TranMinhHuan_QuanLyThuVien.Forms
{
    partial class MainForm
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
            DataGridViewCellStyle centerStyle = new DataGridViewCellStyle();
            pnlTitleBar = new Panel();
            lblAppTitle = new Label();
            lblAppSubtitle = new Label();
            pnlStats = new Panel();
            tlpStats = new TableLayoutPanel();
            pnlCardTotal = new Panel();
            pnlAccentTotal = new Panel();
            lblTitleTotal = new Label();
            lblTotalBooks = new Label();
            lblTotalSub = new Label();
            pnlCardBorrowing = new Panel();
            pnlAccentBorrowing = new Panel();
            lblTitleBorrowing = new Label();
            lblBorrowingCount = new Label();
            lblBorrowingSub = new Label();
            pnlCardOverdue = new Panel();
            pnlAccentOverdue = new Panel();
            lblTitleOverdue = new Label();
            lblOverdueCount = new Label();
            lblOverdueSub = new Label();
            pnlToolbar = new Panel();
            txtSearch = new TextBox();
            cboCategory = new ComboBox();
            cboStatus = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnBorrowManage = new Button();
            pnlGridContainer = new Panel();
            dgvBooks = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPublishYear = new DataGridViewTextBoxColumn();
            colTotalQuantity = new DataGridViewTextBoxColumn();
            colAvailableQuantity = new DataGridViewTextBoxColumn();
            pnlTitleBar.SuspendLayout();
            pnlStats.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlCardTotal.SuspendLayout();
            pnlCardBorrowing.SuspendLayout();
            pnlCardOverdue.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.BackColor = Color.FromArgb(30, 58, 138);
            pnlTitleBar.Controls.Add(lblAppSubtitle);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1100, 62);
            pnlTitleBar.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(20, 10);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(305, 26);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblAppSubtitle.ForeColor = Color.FromArgb(191, 219, 254);
            lblAppSubtitle.Location = new Point(22, 37);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(345, 15);
            lblAppSubtitle.TabIndex = 1;
            lblAppSubtitle.Text = "Quản lý danh mục sách, tìm kiếm lọc nhanh và theo dõi mượn – trả";
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(241, 245, 249);
            pnlStats.Controls.Add(tlpStats);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 62);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(16, 14, 16, 6);
            pnlStats.Size = new Size(1100, 114);
            pnlStats.TabIndex = 1;
            // 
            // tlpStats
            // 
            tlpStats.ColumnCount = 3;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpStats.Controls.Add(pnlCardTotal, 0, 0);
            tlpStats.Controls.Add(pnlCardBorrowing, 1, 0);
            tlpStats.Controls.Add(pnlCardOverdue, 2, 0);
            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Location = new Point(16, 14);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Size = new Size(1068, 94);
            tlpStats.TabIndex = 0;
            // 
            // pnlCardTotal
            // 
            pnlCardTotal.BackColor = Color.White;
            pnlCardTotal.Controls.Add(lblTotalSub);
            pnlCardTotal.Controls.Add(lblTotalBooks);
            pnlCardTotal.Controls.Add(lblTitleTotal);
            pnlCardTotal.Controls.Add(pnlAccentTotal);
            pnlCardTotal.Dock = DockStyle.Fill;
            pnlCardTotal.Location = new Point(0, 0);
            pnlCardTotal.Margin = new Padding(0, 0, 10, 0);
            pnlCardTotal.Name = "pnlCardTotal";
            pnlCardTotal.Size = new Size(345, 94);
            pnlCardTotal.TabIndex = 0;
            // 
            // pnlAccentTotal
            // 
            pnlAccentTotal.BackColor = Color.FromArgb(37, 99, 235);
            pnlAccentTotal.Dock = DockStyle.Left;
            pnlAccentTotal.Location = new Point(0, 0);
            pnlAccentTotal.Name = "pnlAccentTotal";
            pnlAccentTotal.Size = new Size(6, 94);
            pnlAccentTotal.TabIndex = 0;
            // 
            // lblTitleTotal
            // 
            lblTitleTotal.AutoSize = true;
            lblTitleTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleTotal.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleTotal.Location = new Point(20, 12);
            lblTitleTotal.Name = "lblTitleTotal";
            lblTitleTotal.Size = new Size(109, 15);
            lblTitleTotal.TabIndex = 1;
            lblTitleTotal.Text = "TỔNG ĐẦU SÁCH";
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalBooks.ForeColor = Color.FromArgb(30, 58, 138);
            lblTotalBooks.Location = new Point(18, 30);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(134, 37);
            lblTotalBooks.TabIndex = 2;
            lblTotalBooks.Text = "0 đầu sách";
            // 
            // lblTotalSub
            // 
            lblTotalSub.AutoSize = true;
            lblTotalSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblTotalSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalSub.Location = new Point(20, 68);
            lblTotalSub.Name = "lblTotalSub";
            lblTotalSub.Size = new Size(146, 15);
            lblTotalSub.TabIndex = 3;
            lblTotalSub.Text = "Tổng bản: 0  |  Còn lại: 0";
            // 
            // pnlCardBorrowing
            // 
            pnlCardBorrowing.BackColor = Color.White;
            pnlCardBorrowing.Controls.Add(lblBorrowingSub);
            pnlCardBorrowing.Controls.Add(lblBorrowingCount);
            pnlCardBorrowing.Controls.Add(lblTitleBorrowing);
            pnlCardBorrowing.Controls.Add(pnlAccentBorrowing);
            pnlCardBorrowing.Dock = DockStyle.Fill;
            pnlCardBorrowing.Location = new Point(361, 0);
            pnlCardBorrowing.Margin = new Padding(5, 0, 5, 0);
            pnlCardBorrowing.Name = "pnlCardBorrowing";
            pnlCardBorrowing.Size = new Size(346, 94);
            pnlCardBorrowing.TabIndex = 1;
            // 
            // pnlAccentBorrowing
            // 
            pnlAccentBorrowing.BackColor = Color.FromArgb(217, 119, 6);
            pnlAccentBorrowing.Dock = DockStyle.Left;
            pnlAccentBorrowing.Location = new Point(0, 0);
            pnlAccentBorrowing.Name = "pnlAccentBorrowing";
            pnlAccentBorrowing.Size = new Size(6, 94);
            pnlAccentBorrowing.TabIndex = 0;
            // 
            // lblTitleBorrowing
            // 
            lblTitleBorrowing.AutoSize = true;
            lblTitleBorrowing.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleBorrowing.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleBorrowing.Location = new Point(20, 12);
            lblTitleBorrowing.Name = "lblTitleBorrowing";
            lblTitleBorrowing.Size = new Size(121, 15);
            lblTitleBorrowing.TabIndex = 1;
            lblTitleBorrowing.Text = "SÁCH ĐANG MƯỢN";
            // 
            // lblBorrowingCount
            // 
            lblBorrowingCount.AutoSize = true;
            lblBorrowingCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBorrowingCount.ForeColor = Color.FromArgb(180, 83, 9);
            lblBorrowingCount.Location = new Point(18, 30);
            lblBorrowingCount.Name = "lblBorrowingCount";
            lblBorrowingCount.Size = new Size(92, 37);
            lblBorrowingCount.TabIndex = 2;
            lblBorrowingCount.Text = "0 cuốn";
            // 
            // lblBorrowingSub
            // 
            lblBorrowingSub.AutoSize = true;
            lblBorrowingSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblBorrowingSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblBorrowingSub.Location = new Point(20, 68);
            lblBorrowingSub.Name = "lblBorrowingSub";
            lblBorrowingSub.Size = new Size(165, 15);
            lblBorrowingSub.TabIndex = 3;
            lblBorrowingSub.Text = "Số phiếu mượn chưa trả sách";
            // 
            // pnlCardOverdue
            // 
            pnlCardOverdue.BackColor = Color.White;
            pnlCardOverdue.Controls.Add(lblOverdueSub);
            pnlCardOverdue.Controls.Add(lblOverdueCount);
            pnlCardOverdue.Controls.Add(lblTitleOverdue);
            pnlCardOverdue.Controls.Add(pnlAccentOverdue);
            pnlCardOverdue.Dock = DockStyle.Fill;
            pnlCardOverdue.Location = new Point(722, 0);
            pnlCardOverdue.Margin = new Padding(10, 0, 0, 0);
            pnlCardOverdue.Name = "pnlCardOverdue";
            pnlCardOverdue.Size = new Size(346, 94);
            pnlCardOverdue.TabIndex = 2;
            // 
            // pnlAccentOverdue
            // 
            pnlAccentOverdue.BackColor = Color.FromArgb(220, 38, 38);
            pnlAccentOverdue.Dock = DockStyle.Left;
            pnlAccentOverdue.Location = new Point(0, 0);
            pnlAccentOverdue.Name = "pnlAccentOverdue";
            pnlAccentOverdue.Size = new Size(6, 94);
            pnlAccentOverdue.TabIndex = 0;
            // 
            // lblTitleOverdue
            // 
            lblTitleOverdue.AutoSize = true;
            lblTitleOverdue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleOverdue.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleOverdue.Location = new Point(20, 12);
            lblTitleOverdue.Name = "lblTitleOverdue";
            lblTitleOverdue.Size = new Size(106, 15);
            lblTitleOverdue.TabIndex = 1;
            lblTitleOverdue.Text = "PHIẾU QUÁ HẠN";
            // 
            // lblOverdueCount
            // 
            lblOverdueCount.AutoSize = true;
            lblOverdueCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblOverdueCount.ForeColor = Color.FromArgb(185, 28, 28);
            lblOverdueCount.Location = new Point(18, 30);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(97, 37);
            lblOverdueCount.TabIndex = 2;
            lblOverdueCount.Text = "0 phiếu";
            // 
            // lblOverdueSub
            // 
            lblOverdueSub.AutoSize = true;
            lblOverdueSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblOverdueSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblOverdueSub.Location = new Point(20, 68);
            lblOverdueSub.Name = "lblOverdueSub";
            lblOverdueSub.Size = new Size(156, 15);
            lblOverdueSub.TabIndex = 3;
            lblOverdueSub.Text = "Phiếu đã quá ngày hẹn trả";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(241, 245, 249);
            pnlToolbar.Controls.Add(btnBorrowManage);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(cboStatus);
            pnlToolbar.Controls.Add(cboCategory);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 176);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1100, 56);
            pnlToolbar.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(16, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo mã, tên sách, tác giả...";
            txtSearch.Size = new Size(210, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += FilterChanged;
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 9.5F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(234, 15);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(155, 25);
            cboCategory.TabIndex = 1;
            cboCategory.SelectedIndexChanged += FilterChanged;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[]
            {
                "Tất cả trạng thái",
                "Còn sách",
                "Hết sách"
            });
            cboStatus.Location = new Point(397, 15);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(125, 25);
            cboStatus.TabIndex = 2;
            cboStatus.SelectedIndexChanged += FilterChanged;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(666, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 36);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+ Thêm sách";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.FromArgb(2, 132, 199);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(779, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(72, 36);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(859, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(72, 36);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnBorrowManage
            // 
            btnBorrowManage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBorrowManage.BackColor = Color.FromArgb(5, 150, 105);
            btnBorrowManage.Cursor = Cursors.Hand;
            btnBorrowManage.FlatAppearance.BorderSize = 0;
            btnBorrowManage.FlatStyle = FlatStyle.Flat;
            btnBorrowManage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBorrowManage.ForeColor = Color.White;
            btnBorrowManage.Location = new Point(939, 10);
            btnBorrowManage.Name = "btnBorrowManage";
            btnBorrowManage.Size = new Size(145, 36);
            btnBorrowManage.TabIndex = 6;
            btnBorrowManage.Text = "Quản lý Mượn – Trả";
            btnBorrowManage.UseVisualStyleBackColor = false;
            btnBorrowManage.Click += btnBorrowManage_Click;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.FromArgb(241, 245, 249);
            pnlGridContainer.Controls.Add(dgvBooks);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(0, 232);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(16, 4, 16, 16);
            pnlGridContainer.Size = new Size(1100, 428);
            pnlGridContainer.TabIndex = 3;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            alternatingStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvBooks.AlternatingRowsDefaultCellStyle = alternatingStyle;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.FixedSingle;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(30, 41, 59);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            headerStyle.SelectionForeColor = Color.White;
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvBooks.ColumnHeadersHeight = 38;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[]
            {
                colId,
                colTitle,
                colAuthor,
                colCategory,
                colPublishYear,
                colTotalQuantity,
                colAvailableQuantity
            });
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.Font = new Font("Segoe UI", 9.5F);
            dgvBooks.GridColor = Color.FromArgb(226, 232, 240);
            dgvBooks.Location = new Point(16, 4);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowTemplate.Height = 34;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(1068, 408);
            dgvBooks.TabIndex = 0;
            dgvBooks.CellDoubleClick += dgvBooks_CellDoubleClick;
            // 
            // colId
            // 
            colId.FillWeight = 70F;
            colId.HeaderText = "Mã sách";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 210F;
            colTitle.HeaderText = "Tên sách";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.FillWeight = 140F;
            colAuthor.HeaderText = "Tác giả";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 130F;
            colCategory.HeaderText = "Thể loại";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPublishYear
            // 
            centerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPublishYear.DefaultCellStyle = centerStyle;
            colPublishYear.FillWeight = 70F;
            colPublishYear.HeaderText = "Năm XB";
            colPublishYear.Name = "colPublishYear";
            colPublishYear.ReadOnly = true;
            // 
            // colTotalQuantity
            // 
            colTotalQuantity.DefaultCellStyle = centerStyle;
            colTotalQuantity.FillWeight = 75F;
            colTotalQuantity.HeaderText = "Số lượng";
            colTotalQuantity.Name = "colTotalQuantity";
            colTotalQuantity.ReadOnly = true;
            // 
            // colAvailableQuantity
            // 
            colAvailableQuantity.DefaultCellStyle = centerStyle;
            colAvailableQuantity.FillWeight = 75F;
            colAvailableQuantity.HeaderText = "Còn lại";
            colAvailableQuantity.Name = "colAvailableQuantity";
            colAvailableQuantity.ReadOnly = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 660);
            Controls.Add(pnlGridContainer);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlTitleBar);
            MinimumSize = new Size(1000, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Thư viện";
            Load += MainForm_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();
            pnlStats.ResumeLayout(false);
            tlpStats.ResumeLayout(false);
            pnlCardTotal.ResumeLayout(false);
            pnlCardTotal.PerformLayout();
            pnlCardBorrowing.ResumeLayout(false);
            pnlCardBorrowing.PerformLayout();
            pnlCardOverdue.ResumeLayout(false);
            pnlCardOverdue.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar = null!;
        private Label lblAppTitle = null!;
        private Label lblAppSubtitle = null!;
        private Panel pnlStats = null!;
        private TableLayoutPanel tlpStats = null!;
        private Panel pnlCardTotal = null!;
        private Panel pnlAccentTotal = null!;
        private Label lblTitleTotal = null!;
        private Label lblTotalBooks = null!;
        private Label lblTotalSub = null!;
        private Panel pnlCardBorrowing = null!;
        private Panel pnlAccentBorrowing = null!;
        private Label lblTitleBorrowing = null!;
        private Label lblBorrowingCount = null!;
        private Label lblBorrowingSub = null!;
        private Panel pnlCardOverdue = null!;
        private Panel pnlAccentOverdue = null!;
        private Label lblTitleOverdue = null!;
        private Label lblOverdueCount = null!;
        private Label lblOverdueSub = null!;
        private Panel pnlToolbar = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboCategory = null!;
        private ComboBox cboStatus = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnBorrowManage = null!;
        private Panel pnlGridContainer = null!;
        private DataGridView dgvBooks = null!;
        private DataGridViewTextBoxColumn colId = null!;
        private DataGridViewTextBoxColumn colTitle = null!;
        private DataGridViewTextBoxColumn colAuthor = null!;
        private DataGridViewTextBoxColumn colCategory = null!;
        private DataGridViewTextBoxColumn colPublishYear = null!;
        private DataGridViewTextBoxColumn colTotalQuantity = null!;
        private DataGridViewTextBoxColumn colAvailableQuantity = null!;
    }
}
