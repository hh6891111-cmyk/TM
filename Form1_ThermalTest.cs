test
using System;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;


namespace T800PrinterTest
{
    public partial class Form1 : Form
    {
        // UI 元件
        private TextBox txtPrinter = null!;
        private TextBox txtTitle = null!;
        private TextBox txtCarNo = null!;
        private TextBox txtDriver = null!;
        private TextBox txtTrip = null!;
        private TextBox txtCust = null!;
        private TextBox txtUnload = null!;
        private TextBox txtStartTime = null!;
        private TextBox txtEndTime = null!;
        private RichTextBox rtbPreview = null!;
        private Button btnPrint = null!;
        private Button btnRefresh = null!;
        private ComboBox cboPrinters = null!;
        private Label lblStatus = null!;

        public Form1()
        {
            //InitializeComponent();
            this.Text = "TMR 熱感印表機測試工具";
            this.Size = new Size(900, 700);
            this.MinimumSize = new Size(800, 600);
            this.BackColor = Color.FromArgb(20, 24, 34);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            BuildUI();
            LoadPrinters();
            RefreshPreview();
        }

        private void BuildUI()
        {
            // ── 標題列 ──
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(12, 16, 24) };
            var lblTitle = new Label
            {
                Text = "🖨  熱感印表機測試工具  TMR",
                Dock = DockStyle.Fill,
                Font = new Font("Microsoft JhengHei UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 200, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlTitle.Controls.Add(lblTitle);
            this.Controls.Add(pnlTitle);

            // ── 主體：左欄設定 + 右欄預覽 ──
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 420,
                BackColor = Color.FromArgb(20, 24, 34),
                Panel1MinSize = 340,
                Panel2MinSize = 280,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(split);

            BuildLeftPanel(split.Panel1);
            BuildRightPanel(split.Panel2);

            // ── 底部狀態列 ──
            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.FromArgb(12, 16, 24) };
            lblStatus = new Label { Dock = DockStyle.Fill, Font = new Font("Microsoft JhengHei UI", 12f), ForeColor = Color.FromArgb(100, 200, 150), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0) };
            lblStatus.Text = "準備就緒。請確認印表機名稱後按【列印測試】";
            pnlBot.Controls.Add(lblStatus);
            this.Controls.Add(pnlBot);
        }

        private void BuildLeftPanel(Panel p)
        {
            p.BackColor = Color.FromArgb(24, 28, 40);
            p.Padding = new Padding(16, 12, 12, 12);

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                AutoScroll = true,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            p.Controls.Add(flow);

            void Section(string title)
            {
                var lbl = new Label { Text = title, AutoSize = true, Font = new Font("Microsoft JhengHei UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 180, 255), Margin = new Padding(0, 12, 0, 4) };
                flow.Controls.Add(lbl);
            }

            Label MakeLbl(string text) => new Label { Text = text, AutoSize = true, Font = new Font("Microsoft JhengHei UI", 11f), ForeColor = Color.FromArgb(180, 190, 210), Margin = new Padding(0, 8, 0, 2) };

            TextBox MakeTxt(string defVal, int width = 360) => new TextBox
            {
                Text = defVal,
                Font = new Font("Microsoft JhengHei UI", 12f),
                BackColor = Color.FromArgb(36, 42, 58),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(width, 36),
                Margin = new Padding(0, 0, 0, 4)
            };

            // ── 印表機設定 ──
            Section("🖨 印表機");

            flow.Controls.Add(MakeLbl("已安裝印表機："));
            cboPrinters = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Microsoft JhengHei UI", 11f),
                BackColor = Color.FromArgb(36, 42, 58),
                ForeColor = Color.White,
                Size = new Size(360, 36),
                Margin = new Padding(0, 0, 0, 4)
            };
            cboPrinters.SelectedIndexChanged += (s, e) =>
            {
                if (cboPrinters.SelectedItem != null)
                    txtPrinter.Text = cboPrinters.SelectedItem.ToString();
            };
            flow.Controls.Add(cboPrinters);

            flow.Controls.Add(MakeLbl("印表機名稱（手動輸入）："));
            txtPrinter = MakeTxt("WP-T800 Ver.3.10");
            flow.Controls.Add(txtPrinter);

            // ── 列印內容 ──
            Section("📄 列印內容");

            flow.Controls.Add(MakeLbl("標題文字："));
            txtTitle = MakeTxt("TMR 車上出貨系統");
            flow.Controls.Add(txtTitle);

            flow.Controls.Add(MakeLbl("客戶名稱："));
            txtCust = MakeTxt("寵物當家");
            flow.Controls.Add(txtCust);

            flow.Controls.Add(MakeLbl("車牌號碼："));
            txtCarNo = MakeTxt("AAA-111");
            flow.Controls.Add(txtCarNo);

            flow.Controls.Add(MakeLbl("司機姓名："));
            txtDriver = MakeTxt("王大明");
            flow.Controls.Add(txtDriver);

            flow.Controls.Add(MakeLbl("車次："));
            txtTrip = MakeTxt("001");
            flow.Controls.Add(txtTrip);

            flow.Controls.Add(MakeLbl("洩漏重量(KG)："));
            txtUnload = MakeTxt("1020.0");
            flow.Controls.Add(txtUnload);

            flow.Controls.Add(MakeLbl("開始時間："));
            txtStartTime = MakeTxt(DateTime.Now.AddMinutes(-15).ToString("HH:mm:ss"));
            flow.Controls.Add(txtStartTime);

            flow.Controls.Add(MakeLbl("結束時間："));
            txtEndTime = MakeTxt(DateTime.Now.ToString("HH:mm:ss"));
            flow.Controls.Add(txtEndTime);

            // 文字變更時自動更新預覽
            foreach (Control c in flow.Controls)
                if (c is TextBox tb) tb.TextChanged += (s, e) => RefreshPreview();

            // ── 按鈕 ──
            var pnlBtns = new Panel { Size = new Size(360, 110), Margin = new Padding(0, 12, 0, 0) };

            btnRefresh = new Button { Text = "🔄 更新預覽", Location = new Point(0, 0), Size = new Size(165, 50), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(40, 80, 120), ForeColor = Color.White, Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => RefreshPreview();
            pnlBtns.Controls.Add(btnRefresh);

            btnPrint = new Button { Text = "🖨 列印測試", Location = new Point(180, 0), Size = new Size(175, 50), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 130, 80), ForeColor = Color.White, Font = new Font("Microsoft JhengHei UI", 13f, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;
            pnlBtns.Controls.Add(btnPrint);

            var btnSimple = new Button { Text = "⚡ 快速測試列印（最簡內容）", Location = new Point(0, 58), Size = new Size(355, 44), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(60, 50, 20), ForeColor = Color.FromArgb(255, 220, 80), Font = new Font("Microsoft JhengHei UI", 11f), Cursor = Cursors.Hand };
            btnSimple.FlatAppearance.BorderSize = 0;
            btnSimple.Click += BtnSimplePrint_Click;
            pnlBtns.Controls.Add(btnSimple);

            flow.Controls.Add(pnlBtns);
        }

        private void BuildRightPanel(Panel p)
        {
            p.BackColor = Color.FromArgb(18, 22, 30);
            p.Padding = new Padding(12);

            var lblPre = new Label { Text = "📋 列印預覽（模擬）", Dock = DockStyle.Top, Height = 32, Font = new Font("Microsoft JhengHei UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 180, 255), TextAlign = ContentAlignment.MiddleLeft };
            p.Controls.Add(lblPre);

            rtbPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 240),
                ForeColor = Color.Black,
                Font = new Font("Courier New", 11f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            p.Controls.Add(rtbPreview);
        }

        private void LoadPrinters()
        {
            cboPrinters.Items.Clear();
            cboPrinters.Items.Add("（手動輸入）");
            foreach (string name in PrinterSettings.InstalledPrinters)
                cboPrinters.Items.Add(name);
            cboPrinters.SelectedIndex = 0;

            // 嘗試選中預設
            for (int i = 1; i < cboPrinters.Items.Count; i++)
            {
                if (cboPrinters.Items[i]?.ToString()?.Contains("T800") == true ||
                    cboPrinters.Items[i]?.ToString()?.Contains("WP") == true)
                {
                    cboPrinters.SelectedIndex = i;
                    break;
                }
            }
        }

        private void RefreshPreview()
        {
            string title = txtTitle?.Text ?? "";
            string cust = txtCust?.Text ?? "";
            string car = txtCarNo?.Text ?? "";
            string driver = txtDriver?.Text ?? "";
            string trip = txtTrip?.Text ?? "";
            string unload = txtUnload?.Text ?? "";
            string startT = txtStartTime?.Text ?? "";
            string endT = txtEndTime?.Text ?? "";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("================================");
            sb.AppendLine($"  {title}");
            sb.AppendLine($"  列印：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("================================");
            sb.AppendLine($"日期　：{DateTime.Today:yyyy-MM-dd}");
            sb.AppendLine($"車次　：{trip}");
            sb.AppendLine($"車牌　：{car}");
            sb.AppendLine($"司機　：{driver}");
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"客戶　：{cust}");
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"開始　：{startT}");
            sb.AppendLine($"結束　：{endT}");
            sb.AppendLine($"洩漏重量：{unload} KG");
            sb.AppendLine("================================");
            sb.AppendLine("  完成卸料  謝謝");
            sb.AppendLine();

            if (rtbPreview != null) rtbPreview.Text = sb.ToString();
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            PrintContent(full: true);
        }

        private void BtnSimplePrint_Click(object? sender, EventArgs e)
        {
            PrintContent(full: false);
        }

        private void PrintContent(bool full)
        {
            string printerName = txtPrinter?.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(printerName))
            { MessageBox.Show("請輸入印表機名稱", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = printerName;

            if (!pd.PrinterSettings.IsValid)
            {
                var r = MessageBox.Show($"找不到印表機：\n{printerName}\n\n是否仍然嘗試列印？", "印表機警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;
            }

            pd.PrintPage += (s, ev) =>
            {
                float x = 8, y = 8;
                var bold12 = new Font("微軟正黑體", 12, FontStyle.Bold);
                var norm10 = new Font("微軟正黑體", 10);
                var big14 = new Font("微軟正黑體", 14, FontStyle.Bold);

                void Draw(string text, Font f)
                {
                    ev.Graphics.DrawString(text, f, Brushes.Black, x, y);
                    y += f.GetHeight(ev.Graphics) + 2;
                }
                void Sep() => Draw("--------------------------------", norm10);

                if (full)
                {
                    Draw(txtTitle.Text, big14);
                    Draw($"列印：{DateTime.Now:yyyy-MM-dd HH:mm:ss}", norm10);
                    Sep();
                    Draw($"日期　：{DateTime.Today:yyyy-MM-dd}", bold12);
                    Draw($"車次　：{txtTrip.Text}", bold12);
                    Draw($"車牌　：{txtCarNo.Text}", bold12);
                    Draw($"司機　：{txtDriver.Text}", bold12);
                    Sep();
                    Draw($"客戶　：{txtCust.Text}", big14);
                    Sep();
                    Draw($"開始　：{txtStartTime.Text}", norm10);
                    Draw($"結束　：{txtEndTime.Text}", norm10);
                    Draw($"洩漏重量：{txtUnload.Text} KG", big14);
                    Sep();
                    Draw("完成卸料  謝謝", norm10);
                }
                else
                {
                    Draw("TMR 熱感印測試", big14);
                    Draw(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), norm10);
                    Sep();
                    Draw("測試列印成功！", bold12);
                    Draw("T800PrinterTest", norm10);
                }
            };

            try
            {
                pd.Print();
                lblStatus.Text = $"✔ 已送出列印到：{printerName}　{DateTime.Now:HH:mm:ss}";
                lblStatus.ForeColor = Color.FromArgb(80, 240, 160);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"✘ 列印失敗：{ex.Message}";
                lblStatus.ForeColor = Color.FromArgb(240, 80, 80);
                MessageBox.Show($"列印失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

