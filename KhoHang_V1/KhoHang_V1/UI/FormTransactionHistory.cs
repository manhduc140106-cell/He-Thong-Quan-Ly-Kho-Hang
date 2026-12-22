using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using KhoHang_V1.DAL;
using KhoHang_V1.Models;

namespace KhoHang_V1
{
    public class FormTransactionHistory : Form
    {
        private sealed class FilterTypeItem
        {
            public string Value { get; }
            public string Label { get; }

            public FilterTypeItem(string value, string label)
            {
                Value = value;
                Label = label;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private readonly string _initialSku;
        private bool _isBusy;

        private Panel filterCard;
        private Panel gridCard;
        private TextBox txtSku;
        private ComboBox cbType;
        private Button btnFilter;
        private Button btnRefresh;
        private DataGridView dgvHistory;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblRowCount;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;

        public FormTransactionHistory(string initialSku = null)
        {
            _initialSku = initialSku;
            BuildUi();
            Shown += FormTransactionHistory_Shown;
        }

        private void BuildUi()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Lịch sử giao dịch kho";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(245, 246, 250);
            MinimumSize = new Size(760, 460);
            Size = new Size(920, 560);
            StartPosition = FormStartPosition.CenterParent;

            statusStrip = new StatusStrip
            {
                BackColor = Color.White,
                SizingGrip = true
            };
            lblRowCount = new ToolStripStatusLabel("Tổng: 0 giao dịch")
            {
                ForeColor = Color.FromArgb(31, 41, 55),
                Margin = new Padding(8, 2, 16, 2)
            };
            lblStatus = new ToolStripStatusLabel("Sẵn sàng")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(107, 114, 128)
            };
            progressBar = new ToolStripProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Width = 140,
                Visible = false
            };
            statusStrip.Items.Add(lblRowCount);
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(progressBar);

            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            filterCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoSize = true,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 12)
            };
            filterCard.Paint += PaintCardBorder;

            var filterFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            var lblSku = new Label
            {
                Text = "Mã SKU:",
                AutoSize = true,
                ForeColor = Color.FromArgb(31, 41, 55),
                Margin = new Padding(0, 7, 6, 0)
            };

            txtSku = new TextBox
            {
                Width = 180,
                Text = _initialSku ?? string.Empty,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 3, 12, 0)
            };

            var lblType = new Label
            {
                Text = "Loại:",
                AutoSize = true,
                ForeColor = Color.FromArgb(31, 41, 55),
                Margin = new Padding(0, 7, 6, 0)
            };

            cbType = new ComboBox
            {
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 3, 12, 0)
            };
            cbType.Items.Add(new FilterTypeItem(null, "Tất cả"));
            cbType.Items.Add(new FilterTypeItem(TransactionType.In, "Nhập kho (IN)"));
            cbType.Items.Add(new FilterTypeItem(TransactionType.Out, "Xuất kho (OUT)"));
            cbType.SelectedIndex = 0;

            btnFilter = new Button
            {
                Text = "Lọc",
                Width = 90,
                Height = 30,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 8, 0)
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += async (s, e) => await LoadHistoryAsync();

            btnRefresh = new Button
            {
                Text = "Làm mới",
                Width = 96,
                Height = 30,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(31, 41, 55),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 1, 0, 0)
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.Click += async (s, e) =>
            {
                txtSku.Clear();
                cbType.SelectedIndex = 0;
                await LoadHistoryAsync();
            };

            filterFlow.Controls.Add(lblSku);
            filterFlow.Controls.Add(txtSku);
            filterFlow.Controls.Add(lblType);
            filterFlow.Controls.Add(cbType);
            filterFlow.Controls.Add(btnFilter);
            filterFlow.Controls.Add(btnRefresh);
            filterCard.Controls.Add(filterFlow);

            gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1)
            };
            gridCard.Paint += PaintCardBorder;

            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(229, 231, 235),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 30 }
            };
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvHistory.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvHistory.CellFormatting += DgvHistory_CellFormatting;

            gridCard.Controls.Add(dgvHistory);

            layout.Controls.Add(filterCard, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);

            mainContainer.Controls.Add(layout);
            Controls.Add(mainContainer);
            Controls.Add(statusStrip);

            AcceptButton = btnFilter;
        }

        private async void FormTransactionHistory_Shown(object sender, EventArgs e)
        {
            await LoadHistoryAsync();
        }

        private async Task LoadHistoryAsync()
        {
            if (_isBusy)
            {
                return;
            }

            SetBusy(true, "Đang tải lịch sử giao dịch...");
            try
            {
                string skuFilter = string.IsNullOrWhiteSpace(txtSku.Text) ? null : txtSku.Text.Trim();
                var selectedType = cbType.SelectedItem as FilterTypeItem;
                string typeFilter = selectedType != null ? selectedType.Value : null;

                DataTable table = await TransactionDAL.GetTransactionsAsync(skuFilter, typeFilter);
                dgvHistory.DataSource = table;
                ConfigureColumns();

                lblRowCount.Text = string.Format("Tổng: {0} giao dịch", table != null ? table.Rows.Count : 0);
                lblStatus.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi tải dữ liệu";
                MessageBox.Show(this, "Không thể tải lịch sử giao dịch:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, lblStatus.Text);
            }
        }

        private void SetBusy(bool busy, string statusText)
        {
            _isBusy = busy;
            txtSku.Enabled = !busy;
            cbType.Enabled = !busy;
            btnFilter.Enabled = !busy;
            btnRefresh.Enabled = !busy;
            progressBar.Visible = busy;
            lblStatus.Text = statusText;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void ConfigureColumns()
        {
            SetColumnHeader("TransactionID", "ID", 60F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("Id", "ID", 60F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("PSKU", "Mã SKU", 110F, DataGridViewAutoSizeColumnMode.Fill);
            SetColumnHeader("PName", "Tên sản phẩm", 200F, DataGridViewAutoSizeColumnMode.Fill);
            SetColumnHeader("TransactionType", "Loại", 90F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("Type", "Loại", 90F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("Quantity", "Số lượng", 85F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("TransactionDate", "Thời gian", 150F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("CreatedAt", "Thời gian", 150F, DataGridViewAutoSizeColumnMode.None);
            SetColumnHeader("PerformedBy", "Người thao tác", 120F, DataGridViewAutoSizeColumnMode.Fill);
            SetColumnHeader("ActorUsername", "Người thao tác", 120F, DataGridViewAutoSizeColumnMode.Fill);
            SetColumnHeader("CreatedBy", "Người thao tác", 120F, DataGridViewAutoSizeColumnMode.Fill);
        }

        private void SetColumnHeader(string columnName, string headerText, float size, DataGridViewAutoSizeColumnMode mode)
        {
            if (!dgvHistory.Columns.Contains(columnName))
            {
                return;
            }

            DataGridViewColumn col = dgvHistory.Columns[columnName];
            col.HeaderText = headerText;
            col.AutoSizeMode = mode;
            if (mode == DataGridViewAutoSizeColumnMode.None)
            {
                col.Width = (int)size;
            }
            else
            {
                col.FillWeight = size;
            }

            if (columnName == "TransactionDate" || columnName == "CreatedAt")
            {
                col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            else if (columnName == "Quantity")
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void DgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string colName = dgvHistory.Columns[e.ColumnIndex].Name;
            if (colName != "TransactionType" && colName != "Type")
            {
                return;
            }

            string raw = e.Value != null ? e.Value.ToString().Trim().ToUpperInvariant() : string.Empty;
            if (raw == TransactionType.In)
            {
                e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                e.CellStyle.Font = new Font(dgvHistory.Font, FontStyle.Bold);
            }
            else if (raw == TransactionType.Out)
            {
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                e.CellStyle.Font = new Font(dgvHistory.Font, FontStyle.Bold);
            }
        }

        private static void PaintCardBorder(object sender, PaintEventArgs e)
        {
            var panel = sender as Control;
            if (panel == null)
            {
                return;
            }

            using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
    }
}
