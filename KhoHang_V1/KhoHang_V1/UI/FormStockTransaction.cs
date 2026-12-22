using System;
using System.Drawing;
using System.Windows.Forms;
using KhoHang_V1.DAL;
using KhoHang_V1.Models;

namespace KhoHang_V1
{
    public class FormStockTransaction : Form
    {
        private sealed class MovementOption
        {
            public string Value { get; }
            public string Label { get; }

            public MovementOption(string value, string label)
            {
                Value = value;
                Label = label;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private readonly UserSession _session;
        private readonly string _sku;
        private readonly string _productName;
        private readonly int _currentStock;
        private bool _isBusy;

        private Panel cardPanel;
        private Label lblSkuValue;
        private Label lblNameValue;
        private Label lblStockValue;
        private ComboBox cbType;
        private NumericUpDown numQuantity;
        private Label lblError;
        private Button btnConfirm;
        private Button btnCancel;

        public FormStockTransaction(UserSession session, string sku, string productName, int currentStock)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _sku = sku ?? string.Empty;
            _productName = productName ?? string.Empty;
            _currentStock = currentStock;

            BuildUi();
            PopulateMovementOptions();
        }

        private void BuildUi()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Nhập / Xuất kho";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(245, 246, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 320);
            Padding = new Padding(16);

            cardPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20, 16, 20, 16)
            };
            cardPanel.Paint += CardPanel_Paint;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblTitle = new Label
            {
                Text = "Phiếu nhập / xuất kho",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 12)
            };
            layout.Controls.Add(lblTitle, 0, 0);
            layout.SetColumnSpan(lblTitle, 2);

            layout.Controls.Add(CreateFieldLabel("Mã SKU"), 0, 1);
            lblSkuValue = CreateValueLabel(_sku, true);
            layout.Controls.Add(lblSkuValue, 1, 1);

            layout.Controls.Add(CreateFieldLabel("Sản phẩm"), 0, 2);
            lblNameValue = CreateValueLabel(_productName, false);
            layout.Controls.Add(lblNameValue, 1, 2);

            layout.Controls.Add(CreateFieldLabel("Tồn kho hiện tại"), 0, 3);
            lblStockValue = CreateValueLabel(_currentStock.ToString(), true);
            lblStockValue.ForeColor = _currentStock <= 5
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(22, 163, 74);
            layout.Controls.Add(lblStockValue, 1, 3);

            layout.Controls.Add(CreateFieldLabel("Loại giao dịch"), 0, 4);
            cbType = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 4, 0, 8)
            };
            layout.Controls.Add(cbType, 1, 4);

            var lblQty = CreateFieldLabel("Số lượng");
            lblQty.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            lblQty.Margin = new Padding(0, 8, 0, 4);
            numQuantity = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 1000000,
                Value = 1,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 4, 0, 4)
            };

            var errorPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            errorPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            errorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblError = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 8.5F),
                Text = string.Empty,
                Margin = new Padding(0, 6, 0, 4),
                TextAlign = ContentAlignment.TopLeft
            };
            errorPanel.Controls.Add(numQuantity, 0, 0);
            errorPanel.Controls.Add(lblError, 0, 1);

            layout.Controls.Add(lblQty, 0, 5);
            layout.Controls.Add(errorPanel, 1, 5);

            var btnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 0)
            };

            btnCancel = new Button
            {
                Text = "Hủy",
                Width = 90,
                Height = 34,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(31, 41, 55),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            btnConfirm = new Button
            {
                Text = "Xác nhận",
                Width = 110,
                Height = 34,
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += btnConfirm_Click;

            btnBar.Controls.Add(btnCancel);
            btnBar.Controls.Add(btnConfirm);

            layout.Controls.Add(btnBar, 0, 6);
            layout.SetColumnSpan(btnBar, 2);

            cardPanel.Controls.Add(layout);
            Controls.Add(cardPanel);

            AcceptButton = btnConfirm;
            CancelButton = btnCancel;
        }

        private void PopulateMovementOptions()
        {
            cbType.Items.Clear();

            if (Permissions.CanImportStock(_session.Role))
            {
                cbType.Items.Add(new MovementOption(TransactionType.In, "Nhập kho (IN)"));
            }

            if (Permissions.CanExportStock(_session.Role))
            {
                cbType.Items.Add(new MovementOption(TransactionType.Out, "Xuất kho (OUT)"));
            }

            if (cbType.Items.Count > 0)
            {
                cbType.SelectedIndex = 0;
            }

            cbType.Enabled = cbType.Items.Count > 1;
            btnConfirm.Enabled = cbType.Items.Count > 0;
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            cbType.Enabled = !busy && cbType.Items.Count > 1;
            numQuantity.Enabled = !busy;
            btnConfirm.Enabled = !busy && cbType.Items.Count > 0;
            btnCancel.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            lblError.Text = string.Empty;

            var selectedOption = cbType.SelectedItem as MovementOption;
            if (selectedOption == null)
            {
                lblError.Text = "Bạn không có quyền thực hiện giao dịch này.";
                return;
            }

            int quantity = (int)numQuantity.Value;
            if (quantity <= 0)
            {
                lblError.Text = "Số lượng phải lớn hơn 0.";
                return;
            }

            if (selectedOption.Value == TransactionType.Out && quantity > _currentStock)
            {
                lblError.Text = "Số lượng xuất vượt quá tồn kho hiện tại.";
                return;
            }

            SetBusy(true);
            try
            {
                await TransactionDAL.RecordStockMovementAsync(_sku, selectedOption.Value, quantity, _session.Username);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                SetBusy(false);
            }
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, cardPanel.Width - 1, cardPanel.Height - 1);
            }
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(107, 114, 128),
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 8, 4)
            };
        }

        private static Label CreateValueLabel(string text, bool bold)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9.5F, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoSize = false,
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 3, 0, 3)
            };
        }
    }
}
