using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KhoHang_V1.DAL;
using KhoHang_V1.Models;

namespace KhoHang_V1
{
    public partial class FormPreviewExcel : Form
    {
        private readonly DataTable _dt;
        private readonly string _actorUsername;
        private bool _isBusy;

        public FormPreviewExcel(DataTable data, string actorUsername)
        {
            InitializeComponent();
            _dt = data;
            _actorUsername = actorUsername ?? string.Empty;

            StyleGrid();

            int rowCount = _dt != null ? _dt.Rows.Count : 0;
            lblInfo.Text = string.Format("Xem trước dữ liệu nhập từ CSV ({0} dòng)", rowCount);

            if (_dt != null)
            {
                dgvPreview.AutoGenerateColumns = true;
                dgvPreview.DataSource = _dt;
                ConfigureColumns();
            }

            btnLuu.Enabled = rowCount > 0;
        }

        private void StyleGrid()
        {
            dgvPreview.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgvPreview.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvPreview.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvPreview.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvPreview.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvPreview.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvPreview.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        private void ConfigureColumns()
        {
            SetColumn("PSKU", "Mã SKU", 110F);
            SetColumn("PName", "Tên sản phẩm", 220F);
            SetColumn("PCategory", "Danh mục", 130F);
            SetColumn("PLocation", "Vị trí kệ", 100F);
            SetColumn("PStock", "Số lượng", 85F);
        }

        private void SetColumn(string name, string headerText, float fillWeight)
        {
            if (!dgvPreview.Columns.Contains(name))
            {
                return;
            }

            DataGridViewColumn col = dgvPreview.Columns[name];
            col.HeaderText = headerText;
            col.FillWeight = fillWeight;
        }

        private void SetBusy(bool busy, string statusText)
        {
            _isBusy = busy;
            btnLuu.Enabled = !busy && _dt != null && _dt.Rows.Count > 0;
            btnHuy.Enabled = !busy;
            progressBar.Visible = busy;
            lblStatus.Text = statusText ?? string.Empty;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (_isBusy || _dt == null || _dt.Rows.Count == 0)
            {
                return;
            }

            SetBusy(true, "Đang nhập dữ liệu vào kho...");
            try
            {
                CsvImportSummary summary = await ProductDAL.ImportBatchAsync(_dt, _actorUsername);
                string message = string.Format(
                    "Nhập dữ liệu hoàn tất.\n\n- Thêm mới: {0} mã\n- Cộng dồn (trùng SKU): {1} mã\n- Bỏ qua / lỗi: {2} dòng",
                    summary.AddedCount,
                    summary.MergedCount,
                    summary.SkippedCount);

                MessageBox.Show(this, message, "Báo cáo nhập kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                SetBusy(false, "Lỗi nhập dữ liệu.");
                MessageBox.Show(this, "Không thể nhập dữ liệu vào kho:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
            }
        }

        private void footerPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawLine(pen, 0, 0, footerPanel.Width, 0);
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
