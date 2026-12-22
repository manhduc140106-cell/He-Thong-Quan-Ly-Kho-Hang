using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using KhoHang_V1.DAL;

namespace KhoHang_V1
{
    public partial class FormQuanLyTaiKhoan : Form
    {
        private bool _isBusy;

        public FormQuanLyTaiKhoan()
        {
            InitializeComponent();
            StyleGrid();
            if (cbRole.Items.Count > 0)
            {
                cbRole.SelectedIndex = cbRole.Items.Count - 1;
            }
            Shown += FormQuanLyTaiKhoan_Shown;
        }

        private void StyleGrid()
        {
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        private async void FormQuanLyTaiKhoan_Shown(object sender, EventArgs e)
        {
            await RunBusyAsync("Đang tải danh sách tài khoản...", LoadUsersCoreAsync);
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
            btnThem.Enabled = !busy;
            btnSua.Enabled = !busy;
            btnKhoa.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            txtFullName.Enabled = !busy;
            cbRole.Enabled = !busy;
            progressBar.Visible = busy;
            lblStatus.Text = statusText ?? string.Empty;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async Task LoadUsersCoreAsync()
        {
            DataTable dt = await AccountDAL.GetAllUsersAsync();
            dgvUsers.DataSource = dt;
            ConfigureColumns();
            lblRowCount.Text = string.Format("Tổng: {0} tài khoản", dt != null ? dt.Rows.Count : 0);
        }

        private void ConfigureColumns()
        {
            SetColumn("Username", "Tên đăng nhập", 120F);
            SetColumn("FullName", "Họ và tên", 180F);
            SetColumn("UserRole", "Vai trò", 100F);
            SetColumn("IsLocked", "Đã khóa", 80F);
        }

        private void SetColumn(string name, string headerText, float fillWeight)
        {
            if (!dgvUsers.Columns.Contains(name))
            {
                return;
            }

            DataGridViewColumn col = dgvUsers.Columns[name];
            col.HeaderText = headerText;
            col.FillWeight = fillWeight;
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            txtUsername.Text = GetCellValue(row, "Username");
            txtFullName.Text = GetCellValue(row, "FullName");

            string role = GetCellValue(row, "UserRole").Trim();
            int roleIdx = cbRole.Items.IndexOf(role);
            if (roleIdx >= 0)
            {
                cbRole.SelectedIndex = roleIdx;
            }

            bool isLocked = false;
            object lockedVal = dgvUsers.Columns.Contains("IsLocked") ? row.Cells["IsLocked"].Value : null;
            if (lockedVal != null && lockedVal != DBNull.Value)
            {
                isLocked = Convert.ToBoolean(lockedVal);
            }

            btnKhoa.Text = isLocked ? "Mở khóa tài khoản" : "Khóa tài khoản";
            txtPassword.Clear();
        }

        private static string GetCellValue(DataGridViewRow row, string colName)
        {
            if (row.DataGridView == null || !row.DataGridView.Columns.Contains(colName))
            {
                return string.Empty;
            }

            object val = row.Cells[colName].Value;
            return val != null && val != DBNull.Value ? val.ToString() : string.Empty;
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string fullName = txtFullName.Text.Trim();
            string role = cbRole.SelectedItem != null ? cbRole.SelectedItem.ToString() : "Sales";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Vui lòng nhập tên đăng nhập và mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await RunBusyAsync("Đang thêm tài khoản...", async () =>
            {
                bool exists = await AccountDAL.UserExistsAsync(username);
                if (exists)
                {
                    MessageBox.Show(this, "Tên đăng nhập đã tồn tại.", "Trùng tài khoản",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await AccountDAL.AddUserAsync(username, password, fullName, role);
                txtPassword.Clear();
                await LoadUsersCoreAsync();
                MessageBox.Show(this, "Đã tạo tài khoản mới thành công.", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cbRole.SelectedItem != null ? cbRole.SelectedItem.ToString() : "Sales";
            string newPassword = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(this, "Vui lòng chọn tài khoản cần cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await RunBusyAsync("Đang cập nhật tài khoản...", async () =>
            {
                await AccountDAL.UpdateUserAsync(username, fullName, role, newPassword);
                txtPassword.Clear();
                await LoadUsersCoreAsync();
                MessageBox.Show(this, "Đã cập nhật thông tin tài khoản.", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private async void btnKhoa_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(this, "Vui lòng chọn tài khoản cần khóa hoặc mở khóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Không thể khóa tài khoản quản trị mặc định (admin).", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await RunBusyAsync("Đang cập nhật trạng thái...", async () =>
            {
                await AccountDAL.ToggleLockUserAsync(username);
                await LoadUsersCoreAsync();
            });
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
