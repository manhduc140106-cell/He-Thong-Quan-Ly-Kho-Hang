using System;
using System.Drawing;
using System.Windows.Forms;
using KhoHang_V1.DAL;
using KhoHang_V1.Models;

namespace KhoHang_V1
{
    public partial class LoginForm : Form
    {
        private bool _isBusy;

        public UserSession AuthenticatedSession { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void cardPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, cardPanel.Width - 1, cardPanel.Height - 1);
            }
        }

        private void SetBusy(bool busy, string statusText, Color statusColor)
        {
            _isBusy = busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            btnLogin.Enabled = !busy;
            btnThoat.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            lblStatus.ForeColor = statusColor;
            lblStatus.Text = statusText ?? string.Empty;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                if (string.IsNullOrWhiteSpace(username))
                {
                    txtUsername.Focus();
                }
                else
                {
                    txtPassword.Focus();
                }
                return;
            }

            SetBusy(true, "Đang kiểm tra đăng nhập...", Color.FromArgb(37, 99, 235));

            try
            {
                UserSession session = await AccountDAL.AuthenticateAsync(username, password);
                if (session == null)
                {
                    SetBusy(false, "Tên đăng nhập hoặc mật khẩu không đúng.", Color.FromArgb(220, 38, 38));
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                AuthenticatedSession = session;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                SetBusy(false, ex.Message, Color.FromArgb(220, 38, 38));
            }
            catch (Exception ex)
            {
                SetBusy(false, "Không thể kết nối cơ sở dữ liệu: " + ex.Message, Color.FromArgb(220, 38, 38));
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
