using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace W_D1
{
    public partial class FormWork : Form
    {
        private readonly AppConfig    _config;
        private readonly WeightReader? _weightReader;
        private double _currentWeight;

        private DateTimePicker dtpDate    = null!;
        private ComboBox       cboTrip    = null!;
        private ComboBox       cboCar     = null!;  // 車牌下拉
        private ComboBox       cboDriver  = null!;  // 司機下拉
        private Label          lblCarInfo = null!;
        private Label          lblWeight  = null!;
        private DataGridView   dgv        = null!;
        private Button         btnEnter   = null!;
        private Button         btnPrint   = null!;
        private Button         btnReturn  = null!;

        public FormWork(AppConfig config, WeightReader? weightReader, double currentWeight)
        {
            _config        = config;
            _weightReader  = weightReader;
            _currentWeight = currentWeight;

            this.Text            = "工作 - 車次卸料作業";
            this.BackColor       = Color.FromArgb(20, 24, 35);
            this.ForeColor       = Color.White;
            this.Size            = new Size(1080, 780);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;

            BuildUI();
            HookWeight();
            LoadCarDriver();
            LoadTrips();
        }

        private void BuildUI()
        {
            // ══════════════════════════════════════════
            // WinForms Dock 規則：Fill 先加，Bottom/Top 後加
            // 加入順序：
            //   ① dgvPanel  (Fill)   → 先加
            //   ② pnlBot    (Bottom) → 後加
            //   ③ pnlTop    (Top)    → 後加
            //   ④ pnlSel    (Top)    → 最後加
            // ══════════════════════════════════════════

            // ① Fill：DataGridView 容器（最先加）
            var dgvPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 24, 35)
            };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                BackgroundColor = Color.FromArgb(20, 24, 35),
                GridColor = Color.FromArgb(48, 58, 78),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                ColumnHeadersVisible = true,
                Font = new Font("Microsoft JhengHei UI", 13f),
                RowTemplate = { Height = 52 },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            dgv.DefaultCellStyle.BackColor          = Color.FromArgb(26, 32, 44);
            dgv.DefaultCellStyle.ForeColor          = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 96, 175);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 36, 50);
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = Color.FromArgb(38, 46, 68);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Color.FromArgb(150, 200, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font       = new Font("Microsoft JhengHei UI", 13f, FontStyle.Bold);
            dgv.ColumnHeadersHeight      = 44;
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) TryOpenUnload(e.RowIndex); };

            dgvPanel.Controls.Add(dgv);
            this.Controls.Add(dgvPanel);  // ① Fill 先加

            // ② Bottom：底部按鈕列
            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.FromArgb(14, 18, 26) };

            btnEnter = MakeBtn("✔ 進入卸料", Color.FromArgb(0, 125, 85), 14, 12, 200, 46);
            btnEnter.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count > 0) TryOpenUnload(dgv.SelectedRows[0].Index);
                else MessageBox.Show("請先選擇客戶", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            pnlBot.Controls.Add(btnEnter);

            btnPrint = MakeBtn("🖨 列印報表", Color.FromArgb(55, 55, 155), 228, 12, 200, 46);
            btnPrint.Click += BtnPrint_Click;
            pnlBot.Controls.Add(btnPrint);

            btnReturn = MakeBtn("← 離開", Color.FromArgb(78, 36, 36), 442, 12, 140, 46);
            btnReturn.Click += (s, e) => this.Close();
            pnlBot.Controls.Add(btnReturn);

            pnlBot.Controls.Add(new Label
            {
                Text = "雙擊列可直接進入卸料", Location = new Point(604, 22), AutoSize = true,
                ForeColor = Color.FromArgb(90, 100, 130),
                Font = new Font("Microsoft JhengHei UI", 11f), BackColor = Color.Transparent
            });
            this.Controls.Add(pnlBot);  // ② Bottom

            // ③ Top：標題列
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(16, 20, 30) };
            pnlTop.Controls.Add(new Label
            {
                Text = "▶  工作 - 車次卸料作業", Dock = DockStyle.Fill,
                Font = new Font("Microsoft JhengHei UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0)
            });
            this.Controls.Add(pnlTop);  // ③ Top

            // Dock=Top 規則：最後加的顯示在最上方
            // 先加 pnlRow2（車次）→ 再加 pnlSel（日期/車牌/司機）
            // 結果：pnlSel 最上，pnlRow2 其次

            // 車次列（先加，排在下方）
            var pnlRow2 = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(22, 28, 40) };
            pnlRow2.Controls.Add(new Label
            {
                Text = "車次：", Location = new Point(4, 11), AutoSize = true,
                ForeColor = Color.FromArgb(255, 220, 50),
                Font = new Font("Microsoft JhengHei UI", 16f, FontStyle.Bold), BackColor = Color.Transparent
            });
            cboTrip = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft JhengHei UI", 20f, FontStyle.Bold),
                Location = new Point(86, 9), Size = new Size(180, 60),
                BackColor = Color.FromArgb(50, 60, 85), ForeColor = Color.FromArgb(255, 220, 50)
            };
            cboTrip.SelectedIndexChanged += (s, e) => LoadCustomers();
            pnlRow2.Controls.Add(cboTrip);
            this.Controls.Add(pnlRow2);  // 先加（顯示在下方）

            // 日期/車牌/司機列（後加，顯示在最上方）
            var pnlSel = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(26, 32, 44) };

            pnlSel.Controls.Add(new Label
            {
                Text = "日期：", Location = new Point(14, 13), AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold), BackColor = Color.Transparent
            });
            dtpDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Font = new Font("Microsoft JhengHei UI", 12f),
                Location = new Point(72, 9), Size = new Size(148, 30)
            };
            dtpDate.ValueChanged += (s, e) => LoadTrips();
            pnlSel.Controls.Add(dtpDate);

            pnlSel.Controls.Add(new Label
            {
                Text = "車牌：", Location = new Point(232, 13), AutoSize = true,
                ForeColor = Color.FromArgb(180, 200, 255),
                Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold), BackColor = Color.Transparent
            });
            cboCar = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft JhengHei UI", 12f),
                Location = new Point(290, 9), Size = new Size(185, 30),
                BackColor = Color.FromArgb(40, 50, 70), ForeColor = Color.White
            };
            pnlSel.Controls.Add(cboCar);

            pnlSel.Controls.Add(new Label
            {
                Text = "司機：", Location = new Point(480, 13), AutoSize = true,
                ForeColor = Color.FromArgb(180, 200, 255),
                Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold), BackColor = Color.Transparent
            });
            cboDriver = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft JhengHei UI", 12f),
                Location = new Point(540, 9), Size = new Size(185, 30),
                BackColor = Color.FromArgb(40, 50, 70), ForeColor = Color.White
            };
            pnlSel.Controls.Add(cboDriver);

            lblCarInfo = new Label { Text = "", Visible = false };
            pnlSel.Controls.Add(lblCarInfo);

            lblWeight = new Label
            {
                Text = "-- KG", Location = new Point(730, 5), AutoSize = true,
                ForeColor = Color.FromArgb(80, 220, 150),
                Font = new Font("Microsoft JhengHei UI", 20f, FontStyle.Bold), BackColor = Color.Transparent
            };
            pnlSel.Controls.Add(lblWeight);

            this.Controls.Add(pnlSel);  // 後加（顯示最上方）
        }

        private void LoadCarDriver()
        {
            cboCar.Items.Clear();
            cboDriver.Items.Clear();
            cboCar.Items.Add(new W_D1.ComboItem("", "-- 車牌 --"));
            cboDriver.Items.Add(new W_D1.ComboItem("", "-- 司機 --"));

            foreach (var (id, name) in DatabaseHelper.GetCarList())
                cboCar.Items.Add(new W_D1.ComboItem(id, name));
            foreach (var (id, name) in DatabaseHelper.GetDriverList())
                cboDriver.Items.Add(new W_D1.ComboItem(id, name));

            // 從 DISPATCH_LOG 取最新出廠紀錄預設
            var (lastCar, lastDriver) = DatabaseHelper.GetLastDispatchCarDriver();

            // 預設選最新出廠的車牌
            bool carSet = false;
            for (int i = 0; i < cboCar.Items.Count; i++)
            {
                if (cboCar.Items[i] is W_D1.ComboItem ci && ci.Name == lastCar)
                { cboCar.SelectedIndex = i; carSet = true; break; }
            }
            if (!carSet && cboCar.Items.Count > 0) cboCar.SelectedIndex = 0;

            // 預設選最新出廠的司機
            bool drvSet = false;
            for (int i = 0; i < cboDriver.Items.Count; i++)
            {
                if (cboDriver.Items[i] is W_D1.ComboItem di && di.Name == lastDriver)
                { cboDriver.SelectedIndex = i; drvSet = true; break; }
            }
            if (!drvSet && cboDriver.Items.Count > 0) cboDriver.SelectedIndex = 0;
        }

        private void HookWeight()
        {
            if (_weightReader == null) return;
            _weightReader.WeightReceived += w =>
            {
                _currentWeight = w;
                var c = _config.SimulateWeight ? Color.FromArgb(255, 210, 80) : Color.FromArgb(80, 240, 160);
                if (lblWeight.InvokeRequired)
                    lblWeight.Invoke(() => { lblWeight.Text = $"{w:F1} KG"; lblWeight.ForeColor = c; });
                else { lblWeight.Text = $"{w:F1} KG"; lblWeight.ForeColor = c; }
            };
        }

        private void LoadTrips()
        {
            cboTrip.Items.Clear();
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            var trips = DatabaseHelper.GetTripList(date);
            if (trips.Count == 0)
            {
                cboTrip.Items.Add("（無資料）");
                cboTrip.SelectedIndex = 0;
                dgv.DataSource  = null;
                lblCarInfo.Text = "";
                return;
            }
            foreach (var t in trips) cboTrip.Items.Add(t);
            cboTrip.SelectedIndex = 0;
        }

        private void LoadCustomers()
        {
            dgv.DataSource = null;
            string trip = cboTrip.SelectedItem?.ToString() ?? "";
            if (trip == "（無資料）" || string.IsNullOrWhiteSpace(trip)) return;

            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            var dt = DatabaseHelper.GetCustomersForTrip(date, trip);
            dgv.DataSource = dt;

            if (dgv.Columns.Count == 0) return;

            // 先全部隱藏
            foreach (DataGridViewColumn col in dgv.Columns)
                col.Visible = false;

            // 依序顯示需要的欄位
            var colDef = new (string name, string header, int width)[]
            {
                ("CUST_ID",         "客戶編號",      120),
                ("CUST_NAME",       "客戶名稱",      180),
                ("ITEM_NAME",       "品名",          180),
                ("QTY",             "數量(KG)",      110),
                ("PLAN_QTY",        "設重(KG)",      110),
                ("ACTUAL_QTY",      "實際下料(KG)",  140),
                ("FINISH_TRA_FLAG", "狀態",          100),
            };
            foreach (var (name, header, width) in colDef)
            {
                if (!dgv.Columns.Contains(name)) continue;
                var col = dgv.Columns[name];
                col.Visible    = true;
                col.HeaderText = header;
                col.Width      = width;
            }

            // 已完成→綠底
            foreach (DataGridViewRow row in dgv.Rows)
            {
                string flag = row.Cells["FINISH_TRA_FLAG"]?.Value?.ToString() ?? "";
                if (flag == "Y")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(28, 78, 48);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(100, 240, 160);
                }
            }

            lblCarInfo.Text = DatabaseHelper.GetTripCarDriver(date, trip);
        }

        private void TryOpenUnload(int rowIdx)
        {
            var row = dgv.Rows[rowIdx];
            string flag = row.Cells["FINISH_TRA_FLAG"]?.Value?.ToString() ?? "";
            if (flag == "Y")
            {
                MessageBox.Show("此客戶已完成下料，無法再次操作。", "已完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            string trip = cboTrip.SelectedItem?.ToString() ?? "";

            string orderId    = row.Cells["ID"]?.Value?.ToString() ?? "";
            string custId     = row.Cells["CUST_ID"]?.Value?.ToString() ?? "";
            string custName   = row.Cells["CUST_NAME"]?.Value?.ToString() ?? "";
            string itemName   = row.Cells["ITEM_NAME"]?.Value?.ToString() ?? "";
            string saleDate   = row.Cells["SALE_DATE"]?.Value?.ToString() ?? "";
            double qty        = double.TryParse(row.Cells["QTY"]?.Value?.ToString(),      out double q)   ? q   : 0;
            double planQty    = double.TryParse(row.Cells["PLAN_QTY"]?.Value?.ToString(), out double pq)  ? pq  : 0;
            long   vehicleId  = long.TryParse(row.Cells["VEHICLE_ID"]?.Value?.ToString(), out long vid)   ? vid : 0;
            string carVehicle = row.Cells["CAR_VEHICLE"]?.Value?.ToString() ?? "";
            long   driverId   = long.TryParse(row.Cells["DRIVER_ID"]?.Value?.ToString(),  out long did)   ? did : 0;
            string driverName = row.Cells["DRIVER_NAME"]?.Value?.ToString() ?? "";

            // 優先從選擇列的下拉取得車牌/司機
            if (cboCar.SelectedItem is W_D1.ComboItem selCar && !string.IsNullOrEmpty(selCar.Id))
            {
                carVehicle = selCar.Name;
                vehicleId  = long.TryParse(selCar.Id, out long sv) ? sv : 0;
            }
            if (cboDriver.SelectedItem is W_D1.ComboItem selDrv && !string.IsNullOrEmpty(selDrv.Id))
            {
                driverName = selDrv.Name;
                driverId   = long.TryParse(selDrv.Id, out long sd) ? sd : 0;
            }
            // 若下拉未選，嘗試從 ORDER 資料取
            if (string.IsNullOrWhiteSpace(carVehicle))
            {
                carVehicle = DatabaseHelper.GetTripCarNo(date, trip);
                vehicleId  = DatabaseHelper.GetTripVehicleId(date, trip);
                driverName = DatabaseHelper.GetTripDriver(date, trip);
                driverId   = DatabaseHelper.GetTripDriverId(date, trip);
            }

            using var frm = new FormUnload(
                _config, _weightReader, _currentWeight,
                orderId, custId, custName, itemName,
                saleDate, date, trip,
                qty, planQty,
                vehicleId, carVehicle, driverId, driverName);

            if (frm.ShowDialog(this) == DialogResult.OK)
                LoadCustomers();
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            string trip = cboTrip.SelectedItem?.ToString() ?? "";
            string date = dtpDate.Value.ToString("yyyy-MM-dd");
            if (trip == "（無資料）" || string.IsNullOrWhiteSpace(trip))
            { MessageBox.Show("請先選擇車次", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var dt      = DatabaseHelper.GetCustomersForTrip(date, trip);
            string info = DatabaseHelper.GetTripCarDriver(date, trip);
            ThermalPrintHelper.PrintTripReport(dt, trip, date, info);
        }

        private static Button MakeBtn(string t, Color c, int x, int y, int w, int h)
        {
            var btn = new Button
            {
                Text = t, Location = new Point(x, y), Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat, BackColor = c, ForeColor = Color.White,
                Font = new Font("Microsoft JhengHei UI", 13f, FontStyle.Bold),
                Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
