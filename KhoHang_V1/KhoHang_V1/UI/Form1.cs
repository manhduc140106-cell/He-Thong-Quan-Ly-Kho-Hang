using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using KhoHang_V1.Common;
using KhoHang_V1.DAL;
using KhoHang_V1.Models;

namespace KhoHang_V1
{
    public partial class Form1 : Form
    {
        private const int LowStockThreshold = 5;
        private static readonly string[] CsvColumnOrder = { "PSKU", "PName", "PCategory", "PLocation", "PStock" };

        private readonly UserSession _session;
        private bool _isBusy;

        public bool LogoutRequested { get; private set; }

        public Form1()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            _session = new UserSession("dev", "Dev", UserRole.Admin);
            InitializeRuntime();
        }

        public Form1(UserSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            InitializeComponent();
            InitializeRuntime();
        }

        private void InitializeRuntime()
        {
            StyleGrid();
            lblUserBadge.Text = string.Format("{0} ({1})", _session.FullName, _session.Role.ToDisplayName());
            ApplyPermissions();
            cbTimKiemDanhMuc.SelectedIndex = 0;
            Shown += Form1_Shown;
        }

        private void StyleGrid()
        {
            dgvKho.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgvKho.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvKho.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            dgvKho.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvKho.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvKho.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvKho.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvKho.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvKho.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);

            headerPanel.Resize += InvalidateOnResize;
            leftCard.Resize += InvalidateOnResize;
            toolbarCard.Resize += InvalidateOnResize;
            gridCard.Resize += InvalidateOnResize;
        }

        private void ApplyPermissions()
        {
            UserRole role = _session.Role;

            btnQuanLyTaiKhoan.Visible = Permissions.CanManageAccounts(role);
            btnLichSu.Visible = Permissions.CanViewTransactions(role);

            bool canEdit = Permissions.CanEditProducts(role);
            btnThemMoi.Visible = canEdit;
            btnSua.Visible = canEdit;
            btnXoa.Visible = canEdit;
            txtSKU.ReadOnly = !canEdit;
            txtName.ReadOnly = !canEdit;
            txtLocation.ReadOnly = !canEdit;
            cbDanhMuc.Enabled = canEdit;
            numQty.Enabled = canEdit;

            btnNhapExcel.Visible = Permissions.CanImportCsv(role);
            btnXuatExcel.Visible = Permissions.CanExportCsv(role);

            bool canImportStock = Permissions.CanImportStock(role);
            bool canExportStock = Permissions.CanExportStock(role);
            btnNhapXuatKho.Visible = canImportStock || canExportStock;
            if (!canImportStock && canExportStock)
            {
                btnNhapXuatKho.Text = "Xuất kho";
            }
            else
            {
                btnNhapXuatKho.Text = "Nhập / Xuất kho";
            }
        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            await RunBusyAsync("Đang tải dữ liệu kho...", async () =>
            {
                await LoadCategoriesAsync();
                await LoadKhoCoreAsync();
            });
        }

        private async Task RunBusyAsync(string statusText, Func<Task> action)
        {
            if (_isBusy)
            {
                return;
            }

            SetBusy(true, statusText);
            try
            {
                await action();
                lblStatus.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Đã xảy ra lỗi";
                MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, lblStatus.Text);
            }
        }

        private void SetBusy(bool busy, string statusText)
        {
            _isBusy = busy;

            bool canEdit = Permissions.CanEditProducts(_session.Role);
            btnThemMoi.Enabled = !busy;
            btnSua.Enabled = !busy;
            btnXoa.Enabled = !busy;
            btnNhapXuatKho.Enabled = !busy;
            btnTimKiem.Enabled = !busy;
            btnCanhBao.Enabled = !busy;
            btnLamMoi.Enabled = !busy;
            btnNhapExcel.Enabled = !busy;
            btnXuatExcel.Enabled = !busy;
            btnLichSu.Enabled = !busy;
            btnQuanLyTaiKhoan.Enabled = !busy;
            btnDangXuat.Enabled = !busy;
            txtTimKiem.Enabled = !busy;
            cbTimKiemDanhMuc.Enabled = !busy;
            cbDanhMuc.Enabled = !busy && canEdit;
            numQty.Enabled = !busy && canEdit;

            progressBar.Visible = busy;
            lblStatus.Text = statusText ?? string.Empty;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async Task LoadKhoCoreAsync()
        {
            DataTable dt = await ProductDAL.GetAllProductsAsync();
            BindProducts(dt);
        }

        private async Task LoadCategoriesAsync()
        {
            string currentFilter = cbTimKiemDanhMuc.SelectedItem != null
                ? cbTimKiemDanhMuc.SelectedItem.ToString()
                : "Tất cả";
            string currentEditCategory = cbDanhMuc.Text;

            DataTable categoriesTable = await ProductDAL.GetCategoriesAsync();
            var categories = new List<string>();
            if (categoriesTable != null && categoriesTable.Columns.Count > 0)
            {
                foreach (DataRow row in categoriesTable.Rows)
                {
                    string cat = row[0] != DBNull.Value ? row[0].ToString().Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(cat) && !categories.Contains(cat))
                    {
                        categories.Add(cat);
                    }
                }
            }

            cbDanhMuc.Items.Clear();
            cbTimKiemDanhMuc.Items.Clear();
            cbTimKiemDanhMuc.Items.Add("Tất cả");

            foreach (string cat in categories)
            {
                cbDanhMuc.Items.Add(cat);
                cbTimKiemDanhMuc.Items.Add(cat);
            }

            int idx = cbTimKiemDanhMuc.Items.IndexOf(currentFilter);
            cbTimKiemDanhMuc.SelectedIndex = idx >= 0 ? idx : 0;
            cbDanhMuc.Text = currentEditCategory;
        }

        private void BindProducts(DataTable table)
        {
            dgvKho.DataSource = table;
            ConfigureProductGridColumns();
            lblRowCount.Text = string.Format("Tổng: {0} sản phẩm", table != null ? table.Rows.Count : 0);
        }

        private void ConfigureProductGridColumns()
        {
            SetColumn("PSKU", "Mã SKU", 110F);
            SetColumn("PName", "Tên sản phẩm", 230F);
            SetColumn("PCategory", "Danh mục", 130F);
            SetColumn("PLocation", "Vị trí kệ", 100F);
            SetColumn("PStock", "Tồn kho", 85F);

            if (dgvKho.Columns.Contains("PStock"))
            {
                dgvKho.Columns["PStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void SetColumn(string name, string headerText, float fillWeight)
        {
            if (!dgvKho.Columns.Contains(name))
            {
                return;
            }

            DataGridViewColumn col = dgvKho.Columns[name];
            col.HeaderText = headerText;
            col.FillWeight = fillWeight;
        }

        private void PopulateInputsFromRow(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow)
            {
                return;
            }

            txtSKU.Text = GetCellString(row, "PSKU");
            txtName.Text = GetCellString(row, "PName");
            cbDanhMuc.Text = GetCellString(row, "PCategory");
            txtLocation.Text = GetCellString(row, "PLocation");

            int stock;
            if (int.TryParse(GetCellString(row, "PStock"), out stock))
            {
                if (stock < (int)numQty.Minimum) stock = (int)numQty.Minimum;
                if (stock > (int)numQty.Maximum) stock = (int)numQty.Maximum;
                numQty.Value = stock;
            }
            else
            {
                numQty.Value = 0;
            }
        }

        private static string GetCellString(DataGridViewRow row, string columnName)
        {
            if (row.DataGridView == null || !row.DataGridView.Columns.Contains(columnName))
            {
                return string.Empty;
            }

            object val = row.Cells[columnName].Value;
            return val != null && val != DBNull.Value ? val.ToString() : string.Empty;
        }

        private void dgvKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                PopulateInputsFromRow(dgvKho.Rows[e.RowIndex]);
            }
        }

        private void dgvKho_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKho.CurrentRow != null && dgvKho.CurrentRow.Index >= 0)
            {
                PopulateInputsFromRow(dgvKho.CurrentRow);
            }
        }

        private void dgvKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvKho.Columns.Contains("PStock"))
            {
                return;
            }

            object stockValue = dgvKho.Rows[e.RowIndex].Cells["PStock"].Value;
            int stock;
            if (stockValue != null && int.TryParse(stockValue.ToString(), out stock) && stock <= LowStockThreshold)
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private async void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanEditProducts(_session.Role))
            {
                return;
            }

            string sku = txtSKU.Text.Trim();
            string name = txtName.Text.Trim();
            string category = cbDanhMuc.Text.Trim();
            string location = txtLocation.Text.Trim();
            int qty = (int)numQty.Value;

            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Vui lòng nhập mã SKU và tên sản phẩm.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await RunBusyAsync("Đang thêm sản phẩm...", async () =>
            {
                bool exists = await ProductDAL.SkuExistsAsync(sku);
                if (exists)
                {
                    MessageBox.Show(this, "Mã SKU đã tồn tại trong kho.", "Trùng mã SKU",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ProductDAL.AddProductAsync(sku, name, category, location, qty);
                await LoadCategoriesAsync();
                await LoadKhoCoreAsync();
            });
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanEditProducts(_session.Role))
            {
                return;
            }

            string sku = txtSKU.Text.Trim();
            string name = txtName.Text.Trim();
            string category = cbDanhMuc.Text.Trim();
            string location = txtLocation.Text.Trim();
            int qty = (int)numQty.Value;

            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Vui lòng chọn hoặc nhập mã SKU và tên sản phẩm cần cập nhật.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await RunBusyAsync("Đang cập nhật sản phẩm...", async () =>
            {
                int affected = await ProductDAL.UpdateProductAsync(sku, name, category, location, qty);
                if (affected == 0)
                {
                    MessageBox.Show(this, "Không tìm thấy mã SKU để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await LoadCategoriesAsync();
                await LoadKhoCoreAsync();
            });
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanEditProducts(_session.Role))
            {
                return;
            }

            if (dgvKho.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Vui lòng chọn ít nhất một sản phẩm để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var skus = new List<string>();
            foreach (DataGridViewRow row in dgvKho.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    string sku = GetCellString(row, "PSKU").Trim();
                    if (!string.IsNullOrEmpty(sku) && !skus.Contains(sku))
                    {
                        skus.Add(sku);
                    }
                }
            }

            if (skus.Count == 0)
            {
                return;
            }

            string confirmMsg = string.Format("Bạn có chắc muốn xóa {0} sản phẩm đã chọn?", skus.Count);
            if (MessageBox.Show(this, confirmMsg, "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await RunBusyAsync("Đang xóa sản phẩm...", async () =>
            {
                await ProductDAL.DeleteProductsBatchAsync(skus);
                await LoadCategoriesAsync();
                await LoadKhoCoreAsync();
            });
        }

        private async void btnNhapXuatKho_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanImportStock(_session.Role) && !Permissions.CanExportStock(_session.Role))
            {
                return;
            }

            if (dgvKho.CurrentRow == null || dgvKho.CurrentRow.IsNewRow)
            {
                MessageBox.Show(this, "Vui lòng chọn một sản phẩm trong danh sách.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sku = GetCellString(dgvKho.CurrentRow, "PSKU");
            string name = GetCellString(dgvKho.CurrentRow, "PName");
            int stock = 0;
            int.TryParse(GetCellString(dgvKho.CurrentRow, "PStock"), out stock);

            bool shouldRefresh = false;
            using (var dlg = new FormStockTransaction(_session, sku, name, stock))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    shouldRefresh = true;
                }
            }

            if (shouldRefresh)
            {
                await RunBusyAsync("Đang làm mới tồn kho...", LoadKhoCoreAsync);
            }
        }

        private async void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string category = cbTimKiemDanhMuc.SelectedItem != null
                ? cbTimKiemDanhMuc.SelectedItem.ToString()
                : "Tất cả";

            await RunBusyAsync("Đang tìm kiếm...", async () =>
            {
                DataTable dt = await ProductDAL.SearchProductsAsync(keyword, category);
                BindProducts(dt);
            });
        }

        private async void btnCanhBao_Click(object sender, EventArgs e)
        {
            await RunBusyAsync("Đang lọc hàng sắp hết...", async () =>
            {
                DataTable dt = await ProductDAL.GetLowStockAsync(LowStockThreshold);
                BindProducts(dt);
            });
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            if (cbTimKiemDanhMuc.Items.Count > 0)
            {
                cbTimKiemDanhMuc.SelectedIndex = 0;
            }

            await RunBusyAsync("Đang làm mới dữ liệu...", async () =>
            {
                await LoadCategoriesAsync();
                await LoadKhoCoreAsync();
            });
        }

        private async void btnNhapExcel_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanImportCsv(_session.Role))
            {
                return;
            }

            string filePath;
            using (var ofd = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Chọn tệp CSV để nhập kho"
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                filePath = ofd.FileName;
            }

            DataTable previewTable = null;
            await RunBusyAsync("Đang đọc tệp CSV...", async () =>
            {
                previewTable = await Task.Run(() => CsvCodec.ReadCsvToDataTable(filePath));
            });

            if (previewTable == null)
            {
                return;
            }

            if (previewTable.Rows.Count == 0)
            {
                MessageBox.Show(this, "Tệp CSV không có dòng dữ liệu hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool shouldRefresh = false;
            using (var preview = new FormPreviewExcel(previewTable, _session.Username))
            {
                if (preview.ShowDialog(this) == DialogResult.OK)
                {
                    shouldRefresh = true;
                }
            }

            if (shouldRefresh)
            {
                await RunBusyAsync("Đang cập nhật danh sách kho...", async () =>
                {
                    await LoadCategoriesAsync();
                    await LoadKhoCoreAsync();
                });
            }
        }

        private async void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanExportCsv(_session.Role))
            {
                return;
            }

            DataTable exportTable = ExtractCurrentGridTable();
            if (exportTable.Rows.Count == 0)
            {
                MessageBox.Show(this, "Không có dữ liệu để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filePath;
            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "KhoHang.csv",
                Title = "Lưu tệp CSV"
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                filePath = sfd.FileName;
            }

            await RunBusyAsync("Đang xuất tệp CSV...", async () =>
            {
                await Task.Run(() => CsvCodec.WriteDataTableToCsv(filePath, exportTable, CsvColumnOrder));
                MessageBox.Show(this, "Xuất tệp CSV thành công.", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private DataTable ExtractCurrentGridTable()
        {
            var source = dgvKho.DataSource as DataTable;
            if (source != null)
            {
                return source.Copy();
            }

            var table = new DataTable();
            foreach (string col in CsvColumnOrder)
            {
                table.Columns.Add(col, typeof(string));
            }

            foreach (DataGridViewRow row in dgvKho.Rows)
            {
                if (!row.IsNewRow)
                {
                    table.Rows.Add(
                        GetCellString(row, "PSKU"),
                        GetCellString(row, "PName"),
                        GetCellString(row, "PCategory"),
                        GetCellString(row, "PLocation"),
                        GetCellString(row, "PStock"));
                }
            }

            return table;
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanViewTransactions(_session.Role))
            {
                return;
            }

            string selectedSku = dgvKho.CurrentRow != null && !dgvKho.CurrentRow.IsNewRow
                ? GetCellString(dgvKho.CurrentRow, "PSKU")
                : null;

            using (var dlg = new FormTransactionHistory(selectedSku))
            {
                dlg.ShowDialog(this);
            }
        }

        private void btnQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!Permissions.CanManageAccounts(_session.Role))
            {
                return;
            }

            using (var dlg = new FormQuanLyTaiKhoan())
            {
                dlg.ShowDialog(this);
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void InvalidateOnResize(object sender, EventArgs e)
        {
            var control = sender as Control;
            if (control != null)
            {
                control.Invalidate();
            }
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
            }
        }

        private void PaintCardBorder(object sender, PaintEventArgs e)
        {
            var control = sender as Control;
            if (control == null)
            {
                return;
            }

            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
            }
        }
    }
}
