using System.Drawing;
using System.Windows.Forms;

namespace KhoHang_V1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.headerRightFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnQuanLyTaiKhoan = new System.Windows.Forms.Button();
            this.btnLichSu = new System.Windows.Forms.Button();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblRowCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.bodyContainer = new System.Windows.Forms.Panel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblSku = new System.Windows.Forms.Label();
            this.txtSKU = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cbDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.leftButtonsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNhapXuatKho = new System.Windows.Forms.Button();
            this.rightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new System.Windows.Forms.Panel();
            this.toolbarFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cbTimKiemDanhMuc = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnCanhBao = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnNhapExcel = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvKho = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKho)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.headerRightFlow.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.bodyContainer.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftCard.SuspendLayout();
            this.leftLayout.SuspendLayout();
            this.leftButtonsPanel.SuspendLayout();
            this.rightLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            this.toolbarFlow.SuspendLayout();
            this.gridCard.SuspendLayout();
            this.SuspendLayout();
            //
            // headerPanel
            //
            this.headerPanel.AutoSize = true;
            this.headerPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.headerRightFlow);
            this.headerPanel.Controls.Add(this.lblAppTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.MinimumSize = new System.Drawing.Size(0, 56);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(18, 8, 18, 8);
            this.headerPanel.TabIndex = 0;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            //
            // lblAppTitle
            //
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Padding = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "Quản lý kho hàng";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // headerRightFlow
            //
            this.headerRightFlow.AutoSize = true;
            this.headerRightFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.headerRightFlow.Controls.Add(this.btnDangXuat);
            this.headerRightFlow.Controls.Add(this.btnQuanLyTaiKhoan);
            this.headerRightFlow.Controls.Add(this.btnLichSu);
            this.headerRightFlow.Controls.Add(this.lblUserBadge);
            this.headerRightFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this.headerRightFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.headerRightFlow.Name = "headerRightFlow";
            this.headerRightFlow.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.headerRightFlow.TabIndex = 1;
            this.headerRightFlow.WrapContents = false;
            //
            // btnDangXuat
            //
            this.btnDangXuat.AutoSize = true;
            this.btnDangXuat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDangXuat.BackColor = System.Drawing.Color.White;
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDangXuat.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnDangXuat.TabIndex = 0;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            //
            // btnQuanLyTaiKhoan
            //
            this.btnQuanLyTaiKhoan.AutoSize = true;
            this.btnQuanLyTaiKhoan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuanLyTaiKhoan.BackColor = System.Drawing.Color.White;
            this.btnQuanLyTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuanLyTaiKhoan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnQuanLyTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnQuanLyTaiKhoan.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnQuanLyTaiKhoan.Name = "btnQuanLyTaiKhoan";
            this.btnQuanLyTaiKhoan.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnQuanLyTaiKhoan.TabIndex = 1;
            this.btnQuanLyTaiKhoan.Text = "Quản lý tài khoản";
            this.btnQuanLyTaiKhoan.UseVisualStyleBackColor = false;
            this.btnQuanLyTaiKhoan.Click += new System.EventHandler(this.btnQuanLyTaiKhoan_Click);
            //
            // btnLichSu
            //
            this.btnLichSu.AutoSize = true;
            this.btnLichSu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLichSu.BackColor = System.Drawing.Color.White;
            this.btnLichSu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLichSu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnLichSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichSu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLichSu.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnLichSu.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLichSu.Name = "btnLichSu";
            this.btnLichSu.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnLichSu.TabIndex = 2;
            this.btnLichSu.Text = "Lịch sử giao dịch";
            this.btnLichSu.UseVisualStyleBackColor = false;
            this.btnLichSu.Click += new System.EventHandler(this.btnLichSu_Click);
            //
            // lblUserBadge
            //
            this.lblUserBadge.AutoSize = true;
            this.lblUserBadge.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserBadge.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblUserBadge.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
            this.lblUserBadge.Name = "lblUserBadge";
            this.lblUserBadge.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.lblUserBadge.TabIndex = 3;
            this.lblUserBadge.Text = "Người dùng";
            //
            // statusStrip
            //
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblRowCount,
                this.lblStatus,
                this.progressBar});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 1;
            //
            // lblRowCount
            //
            this.lblRowCount.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblRowCount.Margin = new System.Windows.Forms.Padding(8, 2, 16, 2);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Text = "Tổng: 0 sản phẩm";
            //
            // lblStatus
            //
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Sẵn sàng";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // progressBar
            //
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(150, 16);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.Visible = false;
            //
            // bodyContainer
            //
            this.bodyContainer.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.bodyContainer.Controls.Add(this.mainLayout);
            this.bodyContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyContainer.Name = "bodyContainer";
            this.bodyContainer.Padding = new System.Windows.Forms.Padding(16);
            this.bodyContainer.TabIndex = 2;
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.leftCard, 0, 0);
            this.mainLayout.Controls.Add(this.rightLayout, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.TabIndex = 0;
            //
            // leftCard
            //
            this.leftCard.AutoScroll = true;
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.Controls.Add(this.leftLayout);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(18, 16, 18, 16);
            this.leftCard.TabIndex = 0;
            this.leftCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintCardBorder);
            //
            // leftLayout
            //
            this.leftLayout.AutoSize = true;
            this.leftLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.leftLayout.ColumnCount = 1;
            this.leftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.Controls.Add(this.lblFormTitle, 0, 0);
            this.leftLayout.Controls.Add(this.lblSku, 0, 1);
            this.leftLayout.Controls.Add(this.txtSKU, 0, 2);
            this.leftLayout.Controls.Add(this.lblName, 0, 3);
            this.leftLayout.Controls.Add(this.txtName, 0, 4);
            this.leftLayout.Controls.Add(this.lblCategory, 0, 5);
            this.leftLayout.Controls.Add(this.cbDanhMuc, 0, 6);
            this.leftLayout.Controls.Add(this.lblLocation, 0, 7);
            this.leftLayout.Controls.Add(this.txtLocation, 0, 8);
            this.leftLayout.Controls.Add(this.lblQty, 0, 9);
            this.leftLayout.Controls.Add(this.numQty, 0, 10);
            this.leftLayout.Controls.Add(this.leftButtonsPanel, 0, 11);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.RowCount = 12;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftLayout.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Thông tin sản phẩm";
            //
            // lblSku
            //
            this.lblSku.AutoSize = true;
            this.lblSku.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSku.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblSku.Name = "lblSku";
            this.lblSku.TabIndex = 1;
            this.lblSku.Text = "Mã SKU";
            //
            // txtSKU
            //
            this.txtSKU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSKU.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSKU.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSKU.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtSKU.Name = "txtSKU";
            this.txtSKU.TabIndex = 2;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Tên sản phẩm";
            //
            // txtName
            //
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 4;
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Danh mục";
            //
            // cbDanhMuc
            //
            this.cbDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbDanhMuc.FormattingEnabled = true;
            this.cbDanhMuc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cbDanhMuc.Name = "cbDanhMuc";
            this.cbDanhMuc.TabIndex = 6;
            //
            // lblLocation
            //
            this.lblLocation.AutoSize = true;
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.TabIndex = 7;
            this.lblLocation.Text = "Vị trí kệ";
            //
            // txtLocation
            //
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLocation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.TabIndex = 8;
            //
            // lblQty
            //
            this.lblQty.AutoSize = true;
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblQty.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.lblQty.Name = "lblQty";
            this.lblQty.TabIndex = 9;
            this.lblQty.Text = "Số lượng tồn";
            //
            // numQty
            //
            this.numQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numQty.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.numQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numQty.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numQty.Name = "numQty";
            this.numQty.TabIndex = 10;
            //
            // leftButtonsPanel
            //
            this.leftButtonsPanel.AutoSize = true;
            this.leftButtonsPanel.ColumnCount = 1;
            this.leftButtonsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftButtonsPanel.Controls.Add(this.btnThemMoi, 0, 0);
            this.leftButtonsPanel.Controls.Add(this.btnSua, 0, 1);
            this.leftButtonsPanel.Controls.Add(this.btnXoa, 0, 2);
            this.leftButtonsPanel.Controls.Add(this.btnNhapXuatKho, 0, 3);
            this.leftButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftButtonsPanel.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.leftButtonsPanel.Name = "leftButtonsPanel";
            this.leftButtonsPanel.RowCount = 4;
            this.leftButtonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftButtonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftButtonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftButtonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftButtonsPanel.TabIndex = 11;
            //
            // btnThemMoi
            //
            this.btnThemMoi.AutoSize = true;
            this.btnThemMoi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnThemMoi.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThemMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemMoi.FlatAppearance.BorderSize = 0;
            this.btnThemMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemMoi.ForeColor = System.Drawing.Color.White;
            this.btnThemMoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.btnThemMoi.TabIndex = 0;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.UseVisualStyleBackColor = false;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            //
            // btnSua
            //
            this.btnSua.AutoSize = true;
            this.btnSua.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnSua.Name = "btnSua";
            this.btnSua.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.AutoSize = true;
            this.btnXoa.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa đã chọn";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnNhapXuatKho
            //
            this.btnNhapXuatKho.AutoSize = true;
            this.btnNhapXuatKho.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNhapXuatKho.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnNhapXuatKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapXuatKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapXuatKho.FlatAppearance.BorderSize = 0;
            this.btnNhapXuatKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapXuatKho.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNhapXuatKho.ForeColor = System.Drawing.Color.White;
            this.btnNhapXuatKho.Margin = new System.Windows.Forms.Padding(0);
            this.btnNhapXuatKho.Name = "btnNhapXuatKho";
            this.btnNhapXuatKho.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.btnNhapXuatKho.TabIndex = 3;
            this.btnNhapXuatKho.Text = "Nhập / Xuất kho";
            this.btnNhapXuatKho.UseVisualStyleBackColor = false;
            this.btnNhapXuatKho.Click += new System.EventHandler(this.btnNhapXuatKho_Click);
            //
            // rightLayout
            //
            this.rightLayout.ColumnCount = 1;
            this.rightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.rightLayout.Controls.Add(this.gridCard, 0, 1);
            this.rightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rightLayout.Name = "rightLayout";
            this.rightLayout.RowCount = 2;
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightLayout.TabIndex = 1;
            //
            // toolbarCard
            //
            this.toolbarCard.AutoSize = true;
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.Controls.Add(this.toolbarFlow);
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.toolbarCard.TabIndex = 0;
            this.toolbarCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintCardBorder);
            //
            // toolbarFlow
            //
            this.toolbarFlow.AutoSize = true;
            this.toolbarFlow.Controls.Add(this.txtTimKiem);
            this.toolbarFlow.Controls.Add(this.cbTimKiemDanhMuc);
            this.toolbarFlow.Controls.Add(this.btnTimKiem);
            this.toolbarFlow.Controls.Add(this.btnCanhBao);
            this.toolbarFlow.Controls.Add(this.btnLamMoi);
            this.toolbarFlow.Controls.Add(this.btnNhapExcel);
            this.toolbarFlow.Controls.Add(this.btnXuatExcel);
            this.toolbarFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarFlow.Name = "toolbarFlow";
            this.toolbarFlow.TabIndex = 0;
            this.toolbarFlow.WrapContents = true;
            //
            // txtTimKiem
            //
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(0, 6, 8, 6);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(175, 24);
            this.txtTimKiem.TabIndex = 0;
            //
            // cbTimKiemDanhMuc
            //
            this.cbTimKiemDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTimKiemDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbTimKiemDanhMuc.FormattingEnabled = true;
            this.cbTimKiemDanhMuc.Items.AddRange(new object[] { "Tất cả" });
            this.cbTimKiemDanhMuc.Margin = new System.Windows.Forms.Padding(0, 6, 8, 6);
            this.cbTimKiemDanhMuc.Name = "cbTimKiemDanhMuc";
            this.cbTimKiemDanhMuc.Size = new System.Drawing.Size(145, 23);
            this.cbTimKiemDanhMuc.TabIndex = 1;
            //
            // btnTimKiem
            //
            this.btnTimKiem.AutoSize = true;
            this.btnTimKiem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            //
            // btnCanhBao
            //
            this.btnCanhBao.AutoSize = true;
            this.btnCanhBao.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCanhBao.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.btnCanhBao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCanhBao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCanhBao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCanhBao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCanhBao.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCanhBao.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnCanhBao.Name = "btnCanhBao";
            this.btnCanhBao.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnCanhBao.TabIndex = 3;
            this.btnCanhBao.Text = "Sắp hết (<=5)";
            this.btnCanhBao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCanhBao.UseVisualStyleBackColor = false;
            this.btnCanhBao.Click += new System.EventHandler(this.btnCanhBao_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.AutoSize = true;
            this.btnLamMoi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // btnNhapExcel
            //
            this.btnNhapExcel.AutoSize = true;
            this.btnNhapExcel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnNhapExcel.BackColor = System.Drawing.Color.White;
            this.btnNhapExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnNhapExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNhapExcel.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnNhapExcel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.btnNhapExcel.Name = "btnNhapExcel";
            this.btnNhapExcel.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnNhapExcel.TabIndex = 5;
            this.btnNhapExcel.Text = "Nhập CSV";
            this.btnNhapExcel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNhapExcel.UseVisualStyleBackColor = false;
            this.btnNhapExcel.Click += new System.EventHandler(this.btnNhapExcel_Click);
            //
            // btnXuatExcel
            //
            this.btnXuatExcel.AutoSize = true;
            this.btnXuatExcel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnXuatExcel.BackColor = System.Drawing.Color.White;
            this.btnXuatExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.btnXuatExcel.TabIndex = 6;
            this.btnXuatExcel.Text = "Xuất CSV";
            this.btnXuatExcel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            //
            // gridCard
            //
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.dgvKho);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Margin = new System.Windows.Forms.Padding(0);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(1);
            this.gridCard.TabIndex = 1;
            this.gridCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintCardBorder);
            //
            // dgvKho
            //
            this.dgvKho.AllowUserToAddRows = false;
            this.dgvKho.AllowUserToDeleteRows = false;
            this.dgvKho.AllowUserToResizeRows = false;
            this.dgvKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvKho.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKho.EnableHeadersVisualStyles = false;
            this.dgvKho.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvKho.MultiSelect = true;
            this.dgvKho.Name = "dgvKho";
            this.dgvKho.ReadOnly = true;
            this.dgvKho.RowHeadersVisible = false;
            this.dgvKho.RowTemplate.Height = 32;
            this.dgvKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKho.TabIndex = 0;
            this.dgvKho.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKho_CellClick);
            this.dgvKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKho_CellFormatting);
            this.dgvKho.SelectionChanged += new System.EventHandler(this.dgvKho_SelectionChanged);
            //
            // Form1
            //
            this.AcceptButton = this.btnTimKiem;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(1204, 681);
            this.Controls.Add(this.bodyContainer);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1024, 640);
            this.Name = "Form1";
            this.Size = new System.Drawing.Size(1220, 720);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý kho hàng";
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKho)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerRightFlow.ResumeLayout(false);
            this.headerRightFlow.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.bodyContainer.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            this.leftLayout.PerformLayout();
            this.leftButtonsPanel.ResumeLayout(false);
            this.rightLayout.ResumeLayout(false);
            this.rightLayout.PerformLayout();
            this.toolbarCard.ResumeLayout(false);
            this.toolbarCard.PerformLayout();
            this.toolbarFlow.ResumeLayout(false);
            this.toolbarFlow.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.FlowLayoutPanel headerRightFlow;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Button btnLichSu;
        private System.Windows.Forms.Button btnQuanLyTaiKhoan;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblRowCount;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
        private System.Windows.Forms.Panel bodyContainer;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftCard;
        private System.Windows.Forms.TableLayoutPanel leftLayout;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblSku;
        private System.Windows.Forms.TextBox txtSKU;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cbDanhMuc;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.TableLayoutPanel leftButtonsPanel;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNhapXuatKho;
        private System.Windows.Forms.TableLayoutPanel rightLayout;
        private System.Windows.Forms.Panel toolbarCard;
        private System.Windows.Forms.FlowLayoutPanel toolbarFlow;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cbTimKiemDanhMuc;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnCanhBao;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnNhapExcel;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvKho;
    }
}
