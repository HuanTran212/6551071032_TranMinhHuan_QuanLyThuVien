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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlTitleBar = new Panel();
            lblAppSubtitle = new Label();
            lblAppTitle = new Label();
            pnlStats = new Panel();
            tlpStats = new TableLayoutPanel();
            pnlCardTotal = new Panel();
            lblTotalSub = new Label();
            lblTotalBooks = new Label();
            lblTitleTotal = new Label();
            pnlAccentTotal = new Panel();
            pnlCardBorrowing = new Panel();
            lblBorrowingSub = new Label();
            lblBorrowingCount = new Label();
            lblTitleBorrowing = new Label();
            pnlAccentBorrowing = new Panel();
            pnlCardOverdue = new Panel();
            lblOverdueSub = new Label();
            lblOverdueCount = new Label();
            lblTitleOverdue = new Label();
            pnlAccentOverdue = new Panel();
            pnlToolbar = new Panel();
            btnExportCsv = new Button();
            btnBorrowManage = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            cboStatus = new ComboBox();
            cboCategory = new ComboBox();
            txtSearch = new TextBox();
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
            pnlTitleBar.Margin = new Padding(3, 4, 3, 4);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1257, 83);
            pnlTitleBar.TabIndex = 0;
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 9F);
            lblAppSubtitle.ForeColor = Color.FromArgb(191, 219, 254);
            lblAppSubtitle.Location = new Point(25, 49);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(450, 20);
            lblAppSubtitle.TabIndex = 1;
            lblAppSubtitle.Text = "Quản lý danh mục sách, tìm kiếm lọc nhanh và theo dõi mượn – trả";
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(23, 13);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(387, 35);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(241, 245, 249);
            pnlStats.Controls.Add(tlpStats);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 83);
            pnlStats.Margin = new Padding(3, 4, 3, 4);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(18, 19, 18, 8);
            pnlStats.Size = new Size(1257, 152);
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
            tlpStats.Location = new Point(18, 19);
            tlpStats.Margin = new Padding(3, 4, 3, 4);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Size = new Size(1221, 125);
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
            pnlCardTotal.Margin = new Padding(0, 0, 11, 0);
            pnlCardTotal.Name = "pnlCardTotal";
            pnlCardTotal.Size = new Size(395, 125);
            pnlCardTotal.TabIndex = 0;
            // 
            // lblTotalSub
            // 
            lblTotalSub.AutoSize = true;
            lblTotalSub.Font = new Font("Segoe UI", 8.5F);
            lblTotalSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalSub.Location = new Point(23, 91);
            lblTotalSub.Name = "lblTotalSub";
            lblTotalSub.Size = new Size(168, 20);
            lblTotalSub.TabIndex = 3;
            lblTotalSub.Text = "Tổng bản: 0  |  Còn lại: 0";
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalBooks.ForeColor = Color.FromArgb(30, 58, 138);
            lblTotalBooks.Location = new Point(21, 40);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(188, 46);
            lblTotalBooks.TabIndex = 2;
            lblTotalBooks.Text = "0 đầu sách";
            // 
            // lblTitleTotal
            // 
            lblTitleTotal.AutoSize = true;
            lblTitleTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleTotal.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleTotal.Location = new Point(23, 16);
            lblTitleTotal.Name = "lblTitleTotal";
            lblTitleTotal.Size = new Size(132, 20);
            lblTitleTotal.TabIndex = 1;
            lblTitleTotal.Text = "TỔNG ĐẦU SÁCH";
            // 
            // pnlAccentTotal
            // 
            pnlAccentTotal.BackColor = Color.FromArgb(37, 99, 235);
            pnlAccentTotal.Dock = DockStyle.Left;
            pnlAccentTotal.Location = new Point(0, 0);
            pnlAccentTotal.Margin = new Padding(3, 4, 3, 4);
            pnlAccentTotal.Name = "pnlAccentTotal";
            pnlAccentTotal.Size = new Size(7, 125);
            pnlAccentTotal.TabIndex = 0;
            // 
            // pnlCardBorrowing
            // 
            pnlCardBorrowing.BackColor = Color.White;
            pnlCardBorrowing.Controls.Add(lblBorrowingSub);
            pnlCardBorrowing.Controls.Add(lblBorrowingCount);
            pnlCardBorrowing.Controls.Add(lblTitleBorrowing);
            pnlCardBorrowing.Controls.Add(pnlAccentBorrowing);
            pnlCardBorrowing.Dock = DockStyle.Fill;
            pnlCardBorrowing.Location = new Point(412, 0);
            pnlCardBorrowing.Margin = new Padding(6, 0, 6, 0);
            pnlCardBorrowing.Name = "pnlCardBorrowing";
            pnlCardBorrowing.Size = new Size(395, 125);
            pnlCardBorrowing.TabIndex = 1;
            // 
            // lblBorrowingSub
            // 
            lblBorrowingSub.AutoSize = true;
            lblBorrowingSub.Font = new Font("Segoe UI", 8.5F);
            lblBorrowingSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblBorrowingSub.Location = new Point(23, 91);
            lblBorrowingSub.Name = "lblBorrowingSub";
            lblBorrowingSub.Size = new Size(201, 20);
            lblBorrowingSub.TabIndex = 3;
            lblBorrowingSub.Text = "Số phiếu mượn chưa trả sách";
            // 
            // lblBorrowingCount
            // 
            lblBorrowingCount.AutoSize = true;
            lblBorrowingCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBorrowingCount.ForeColor = Color.FromArgb(180, 83, 9);
            lblBorrowingCount.Location = new Point(21, 40);
            lblBorrowingCount.Name = "lblBorrowingCount";
            lblBorrowingCount.Size = new Size(128, 46);
            lblBorrowingCount.TabIndex = 2;
            lblBorrowingCount.Text = "0 cuốn";
            // 
            // lblTitleBorrowing
            // 
            lblTitleBorrowing.AutoSize = true;
            lblTitleBorrowing.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleBorrowing.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleBorrowing.Location = new Point(23, 16);
            lblTitleBorrowing.Name = "lblTitleBorrowing";
            lblTitleBorrowing.Size = new Size(151, 20);
            lblTitleBorrowing.TabIndex = 1;
            lblTitleBorrowing.Text = "SÁCH ĐANG MƯỢN";
            // 
            // pnlAccentBorrowing
            // 
            pnlAccentBorrowing.BackColor = Color.FromArgb(217, 119, 6);
            pnlAccentBorrowing.Dock = DockStyle.Left;
            pnlAccentBorrowing.Location = new Point(0, 0);
            pnlAccentBorrowing.Margin = new Padding(3, 4, 3, 4);
            pnlAccentBorrowing.Name = "pnlAccentBorrowing";
            pnlAccentBorrowing.Size = new Size(7, 125);
            pnlAccentBorrowing.TabIndex = 0;
            // 
            // pnlCardOverdue
            // 
            pnlCardOverdue.BackColor = Color.White;
            pnlCardOverdue.Controls.Add(lblOverdueSub);
            pnlCardOverdue.Controls.Add(lblOverdueCount);
            pnlCardOverdue.Controls.Add(lblTitleOverdue);
            pnlCardOverdue.Controls.Add(pnlAccentOverdue);
            pnlCardOverdue.Dock = DockStyle.Fill;
            pnlCardOverdue.Location = new Point(824, 0);
            pnlCardOverdue.Margin = new Padding(11, 0, 0, 0);
            pnlCardOverdue.Name = "pnlCardOverdue";
            pnlCardOverdue.Size = new Size(397, 125);
            pnlCardOverdue.TabIndex = 2;
            // 
            // lblOverdueSub
            // 
            lblOverdueSub.AutoSize = true;
            lblOverdueSub.Font = new Font("Segoe UI", 8.5F);
            lblOverdueSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblOverdueSub.Location = new Point(23, 91);
            lblOverdueSub.Name = "lblOverdueSub";
            lblOverdueSub.Size = new Size(181, 20);
            lblOverdueSub.TabIndex = 3;
            lblOverdueSub.Text = "Phiếu đã quá ngày hẹn trả";
            // 
            // lblOverdueCount
            // 
            lblOverdueCount.AutoSize = true;
            lblOverdueCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblOverdueCount.ForeColor = Color.FromArgb(185, 28, 28);
            lblOverdueCount.Location = new Point(21, 40);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(139, 46);
            lblOverdueCount.TabIndex = 2;
            lblOverdueCount.Text = "0 phiếu";
            // 
            // lblTitleOverdue
            // 
            lblTitleOverdue.AutoSize = true;
            lblTitleOverdue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleOverdue.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitleOverdue.Location = new Point(23, 16);
            lblTitleOverdue.Name = "lblTitleOverdue";
            lblTitleOverdue.Size = new Size(128, 20);
            lblTitleOverdue.TabIndex = 1;
            lblTitleOverdue.Text = "PHIẾU QUÁ HẠN";
            // 
            // pnlAccentOverdue
            // 
            pnlAccentOverdue.BackColor = Color.FromArgb(220, 38, 38);
            pnlAccentOverdue.Dock = DockStyle.Left;
            pnlAccentOverdue.Location = new Point(0, 0);
            pnlAccentOverdue.Margin = new Padding(3, 4, 3, 4);
            pnlAccentOverdue.Name = "pnlAccentOverdue";
            pnlAccentOverdue.Size = new Size(7, 125);
            pnlAccentOverdue.TabIndex = 0;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(241, 245, 249);
            pnlToolbar.Controls.Add(btnExportCsv);
            pnlToolbar.Controls.Add(btnBorrowManage);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(cboStatus);
            pnlToolbar.Controls.Add(cboCategory);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 235);
            pnlToolbar.Margin = new Padding(3, 4, 3, 4);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1257, 75);
            pnlToolbar.TabIndex = 2;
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
            btnExportCsv.Location = new Point(648, 13);
            btnExportCsv.Margin = new Padding(3, 4, 3, 4);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(104, 48);
            btnExportCsv.TabIndex = 7;
            btnExportCsv.Text = "Xuất CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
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
            btnBorrowManage.Location = new Point(1073, 13);
            btnBorrowManage.Margin = new Padding(3, 4, 3, 4);
            btnBorrowManage.Name = "btnBorrowManage";
            btnBorrowManage.Size = new Size(166, 48);
            btnBorrowManage.TabIndex = 6;
            btnBorrowManage.Text = "Quản lý Mượn – Trả";
            btnBorrowManage.UseVisualStyleBackColor = false;
            btnBorrowManage.Click += btnBorrowManage_Click;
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
            btnDelete.Location = new Point(982, 13);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 48);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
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
            btnEdit.Location = new Point(890, 13);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 48);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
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
            btnAdd.Location = new Point(761, 13);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 48);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+ Thêm sách";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Còn sách", "Hết sách" });
            cboStatus.Location = new Point(384, 20);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(135, 29);
            cboStatus.TabIndex = 2;
            cboStatus.SelectedIndexChanged += FilterChanged;
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 9.5F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(226, 20);
            cboCategory.Margin = new Padding(3, 4, 3, 4);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(150, 29);
            cboCategory.TabIndex = 1;
            cboCategory.SelectedIndexChanged += FilterChanged;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(18, 20);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo mã, tên sách, tác giả...";
            txtSearch.Size = new Size(200, 29);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += FilterChanged;
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.FromArgb(241, 245, 249);
            pnlGridContainer.Controls.Add(dgvBooks);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(0, 310);
            pnlGridContainer.Margin = new Padding(3, 4, 3, 4);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(18, 5, 18, 21);
            pnlGridContainer.Size = new Size(1257, 570);
            pnlGridContainer.TabIndex = 3;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.ColumnHeadersHeight = 38;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colId, colTitle, colAuthor, colCategory, colPublishYear, colTotalQuantity, colAvailableQuantity });
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.Font = new Font("Segoe UI", 9.5F);
            dgvBooks.GridColor = Color.FromArgb(226, 232, 240);
            dgvBooks.Location = new Point(18, 5);
            dgvBooks.Margin = new Padding(3, 4, 3, 4);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.RowTemplate.Height = 34;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(1221, 544);
            dgvBooks.TabIndex = 0;
            dgvBooks.CellDoubleClick += dgvBooks_CellDoubleClick;
            // 
            // colId
            // 
            colId.FillWeight = 70F;
            colId.HeaderText = "Mã sách";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 210F;
            colTitle.HeaderText = "Tên sách";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.FillWeight = 140F;
            colAuthor.HeaderText = "Tác giả";
            colAuthor.MinimumWidth = 6;
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 130F;
            colCategory.HeaderText = "Thể loại";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPublishYear
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPublishYear.DefaultCellStyle = dataGridViewCellStyle3;
            colPublishYear.FillWeight = 70F;
            colPublishYear.HeaderText = "Năm XB";
            colPublishYear.MinimumWidth = 6;
            colPublishYear.Name = "colPublishYear";
            colPublishYear.ReadOnly = true;
            // 
            // colTotalQuantity
            // 
            colTotalQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            colTotalQuantity.FillWeight = 75F;
            colTotalQuantity.HeaderText = "Số lượng";
            colTotalQuantity.MinimumWidth = 6;
            colTotalQuantity.Name = "colTotalQuantity";
            colTotalQuantity.ReadOnly = true;
            // 
            // colAvailableQuantity
            // 
            colAvailableQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            colAvailableQuantity.FillWeight = 75F;
            colAvailableQuantity.HeaderText = "Còn lại";
            colAvailableQuantity.MinimumWidth = 6;
            colAvailableQuantity.Name = "colAvailableQuantity";
            colAvailableQuantity.ReadOnly = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1257, 880);
            Controls.Add(pnlGridContainer);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlStats);
            Controls.Add(pnlTitleBar);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 731);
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
        private Button btnExportCsv = null!;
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
