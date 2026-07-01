using EOSDigital.API;
using EOSDigital.SDK;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoboothNative
{
    public partial class Form1 : Form
    {
        // --- KAMERA ---
        CanonAPI CameraAPI;
        Camera MainCamera;
        string BaseFolder = @"C:\PB_FOTO";

        // --- SESSION LOGIC ---
        int CurrentPhotoIndex = 0;
        int TotalTakes = 2; // Default, nanti ditimpa oleh Preset
        List<string> SessionPhotos = new List<string>();
        bool IsShooting = false;
        private DateTime _lastClickTime = DateTime.MinValue;

        // --- DATA KONFIGURASI ---
        AppConfig CurrentConfig = new AppConfig();
        PresetConfig ActivePreset = null;

        // --- PALET WARNA ---
        Color colorBg = Color.White;
        Color colorNavy = Color.FromArgb(10, 25, 47);
        Color colorInputBg = Color.FromArgb(241, 245, 249);

        // UI CONTROLS
        Button btnShowPass = new Button();
        Label lblBattery = new Label();
        Button btnReconnect = new Button();
        bool isPassVisible = false;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.Text = "PHOTOBOOTH";

            if (!Directory.Exists(BaseFolder)) Directory.CreateDirectory(BaseFolder);

            // Wiring Event
            btnLogin.Click += BtnLogin_Click;
            if (btnConnect != null) btnConnect.Click += BtnConnect_Click;
            btnTestLiveView.Click += BtnTestLiveView_Click;
            btnGoToMain.Click += BtnGoToMain_Click;

            btnShutter.Click += BtnShutter_Click;
            btnRetake.Click += BtnRetake_Click;
            btnNext.Click += BtnNext_Click;
            btnSettings.Click += BtnSettings_Click;

            lblPresetName.Click += LblPresetName_Click;
            lblPresetName.Cursor = Cursors.Hand;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try { CameraAPI = new CanonAPI(); RefreshCameraList(); } catch { }

            // 1. SETUP WINDOW
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = colorBg;

            // 2. SETUP PANEL
            StyleLoginPanel();
            StyleSetupPanel();

            // 3. SETUP LIVE VIEW
            liveViewPic.Dock = DockStyle.None;
            liveViewPic.SizeMode = PictureBoxSizeMode.Zoom;
            liveViewPic.BackColor = Color.Black;

            if (pnlPreviewOverlay != null) { pnlPreviewOverlay.Dock = DockStyle.None; pnlPreviewOverlay.BackColor = Color.FromArgb(240, 240, 240); }
            if (imgResult != null) { imgResult.Dock = DockStyle.None; imgResult.SizeMode = PictureBoxSizeMode.Zoom; imgResult.BackColor = Color.Transparent; }

            pnlLogin.Visible = true;
            pnlSetup.Visible = false;
            pnlMain.Visible = false;
            pnlLogin.BringToFront();

            // 4. SETUP UI PHOTOBOOTH
            lblCountdown.Parent = liveViewPic;
            lblPresetName.Parent = liveViewPic;
            lblPhotoCount.Parent = liveViewPic;
            btnSettings.Parent = liveViewPic;
            btnShutter.Parent = liveViewPic;

            // UI BATERAI & RECONNECT
            lblBattery.Parent = liveViewPic;
            lblBattery.BackColor = Color.Transparent;
            lblBattery.ForeColor = Color.LimeGreen;
            lblBattery.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBattery.AutoSize = true;
            lblBattery.Text = "--%";

            btnReconnect.Parent = liveViewPic;
            btnReconnect.FlatStyle = FlatStyle.Flat;
            btnReconnect.FlatAppearance.BorderSize = 0;
            btnReconnect.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnReconnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btnReconnect.BackColor = Color.Transparent;
            btnReconnect.ForeColor = Color.White;
            btnReconnect.Text = "↻";
            btnReconnect.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            btnReconnect.Size = new System.Drawing.Size(40, 40);
            btnReconnect.Cursor = Cursors.Hand;
            btnReconnect.Click += BtnReconnect_Click;

            lblCountdown.BackColor = Color.Transparent;
            lblPresetName.BackColor = Color.Transparent;
            lblPhotoCount.BackColor = Color.Transparent;

            // Style Tombol
            StyleRoundButton(btnSettings, Color.White, Color.Black);
            btnSettings.Text = "⚙"; btnSettings.Font = new Font("Segoe UI", 20, FontStyle.Bold); btnSettings.Size = new System.Drawing.Size(60, 60);

            StyleRoundButton(btnShutter, Color.White, Color.Black);
            btnShutter.Text = ""; btnShutter.Size = new System.Drawing.Size(100, 100);

            StyleBoxButton(btnRetake, colorNavy, Color.White);
            btnRetake.Text = "Ulangi"; btnRetake.Size = new System.Drawing.Size(150, 50);

            StyleBoxButton(btnNext, colorNavy, Color.White);
            btnNext.Text = "Lanjut"; btnNext.Size = new System.Drawing.Size(150, 50);

            try
            {
                lblPresetName.Font = new Font("Great Vibes", 36, FontStyle.Regular);
                lblCountdown.Font = new Font("Poppins", 150, FontStyle.Bold);
                lblPhotoCount.Font = new Font("Poppins", 14, FontStyle.Bold);
                btnRetake.Font = new Font("Poppins", 10, FontStyle.Regular);
                btnNext.Font = new Font("Poppins", 10, FontStyle.Bold);
            }
            catch { }

            LoadSettings();
        }

        // --- RECONNECT LOGIC ---
        private void BtnReconnect_Click(object sender, EventArgs e)
        {
            lblBattery.Text = "...";
            lblBattery.ForeColor = Color.Yellow;
            Application.DoEvents();

            Task.Run(() =>
            {
                try
                {
                    if (MainCamera != null)
                    {
                        try { MainCamera.LiveViewUpdated -= MainCamera_LiveViewUpdated; } catch { }
                        try { MainCamera.DownloadReady -= MainCamera_DownloadReady; } catch { }
                        try { MainCamera.StateChanged -= MainCamera_StateChanged; } catch { }
                        try { if (MainCamera.IsLiveViewOn) MainCamera.StopLiveView(); } catch { }
                        try { MainCamera.CloseSession(); } catch { }
                        try { MainCamera.Dispose(); } catch { }
                        MainCamera = null;
                    }
                    Thread.Sleep(1000);
                    try { CameraAPI.Dispose(); } catch { }
                    CameraAPI = new CanonAPI();
                    var cameras = CameraAPI.GetCameraList();
                    if (cameras.Count > 0)
                    {
                        MainCamera = cameras[0];
                        MainCamera.OpenSession();
                        MainCamera.LiveViewUpdated += MainCamera_LiveViewUpdated;
                        MainCamera.DownloadReady += MainCamera_DownloadReady;
                        MainCamera.StateChanged += MainCamera_StateChanged;
                        MainCamera.SetSetting(PropertyID.SaveTo, (uint)2);
                        MainCamera.SetCapacity(4096, int.MaxValue);
                        Thread.Sleep(500);
                        MainCamera.StartLiveView();
                        this.Invoke((Action)(() => { MessageBox.Show("Kamera Terhubung Kembali!"); CheckBattery(); }));
                    }
                    else
                    {
                        this.Invoke((Action)(() => { MessageBox.Show("Kamera tidak ditemukan!"); lblBattery.Text = "X"; lblBattery.ForeColor = Color.Red; }));
                    }
                }
                catch (Exception ex) { this.Invoke((Action)(() => MessageBox.Show("Error Reconnect: " + ex.Message))); }
            });
        }

        private void MainCamera_StateChanged(Camera sender, StateEventID eventID, int parameter)
        {
            if (eventID == StateEventID.Shutdown) return;
            try { this.Invoke((Action)delegate { CheckBattery(); }); } catch { }
        }

        private void CheckBattery()
        {
            if (MainCamera == null || !MainCamera.SessionOpen) return;
            try
            {
                int batLevel = MainCamera.GetInt32Setting(PropertyID.BatteryLevel);
                string text = ""; Color warnColor = Color.LimeGreen;
                if (batLevel == 0) { text = "0%"; warnColor = Color.Red; }
                else if (batLevel == 1000) { text = "AC"; warnColor = Color.Cyan; }
                else { text = batLevel + "%"; if (batLevel <= 15) warnColor = Color.Red; else if (batLevel <= 50) warnColor = Color.Yellow; }
                lblBattery.Text = text; lblBattery.ForeColor = warnColor;
                if (batLevel > 0 && batLevel <= 10 && !IsShooting) lblBattery.ForeColor = (lblBattery.ForeColor == Color.Red) ? Color.White : Color.Red;
            }
            catch { lblBattery.Text = "OK"; }
        }

        // --- START SESI BARU (RESET INDEX) ---
        private void StartNewSession()
        {
            CurrentPhotoIndex = 0;
            SessionPhotos.Clear();

            if (ActivePreset != null)
            {
                TotalTakes = ActivePreset.SlotCount;
                if (TotalTakes < 1) TotalTakes = 1;
            }
            else
            {
                TotalTakes = 2; // Default jika tidak ada preset
            }

            // Pastikan List string foto siap menampung
            for (int i = 0; i < TotalTakes; i++) SessionPhotos.Add("");

            UpdateUI();
            pnlMain.Visible = true;
        }

        private void BtnShutter_Click(object sender, EventArgs e) { if (IsShooting) return; if (CurrentPhotoIndex >= TotalTakes) return; StartCountdownAsync(); }

        private async void StartCountdownAsync()
        {
            IsShooting = true; btnShutter.Visible = false;
            int duration = 5; try { dynamic cfg = CurrentConfig; if (cfg.CountdownDuration > 0) duration = cfg.CountdownDuration; } catch { }
            try
            {
                for (int i = duration; i > 0; i--) { lblCountdown.Text = i.ToString(); lblCountdown.Visible = true; lblCountdown.BringToFront(); lblCountdown.ForeColor = Color.White; SystemSounds.Asterisk.Play(); await Task.Delay(1000); }
                lblCountdown.Text = "TAHAN.."; lblCountdown.ForeColor = Color.White; lblCountdown.Visible = true; lblCountdown.BringToFront(); SystemSounds.Exclamation.Play(); await Task.Delay(800); lblCountdown.Visible = false;
                await Task.Run(() => {
                    if (MainCamera != null && MainCamera.SessionOpen)
                    {
                        if (MainCamera.IsLiveViewOn)
                        {
                            MainCamera.StopLiveView();
                            Thread.Sleep(1000); // Beri waktu 1 detik agar cermin 1200D benar-benar tertutup
                        }

                        // Kirim perintah jepret
                        MainCamera.SendCommand(CameraCommand.PressShutterButton, (int)ShutterButton.Completely);
                        Thread.Sleep(200);
                        MainCamera.SendCommand(CameraCommand.PressShutterButton, (int)ShutterButton.OFF);
                    }
                });


            }
            catch (Exception ex) { MessageBox.Show("Gagal Jepret: " + ex.Message); IsShooting = false; btnShutter.Visible = true; }
            finally { lblCountdown.ForeColor = Color.White; }
        }

        // --- BAGIAN DOWNLOAD (HASIL FOTO) ---
        private void MainCamera_DownloadReady(Camera sender, DownloadInfo Info)
        {
            try
            {
                string fileName = "FOTO_" + DateTime.Now.Ticks + ".jpg";
                sender.DownloadFile(Info, BaseFolder);
                Thread.Sleep(500);

                this.Invoke((Action)(() =>
                {
                    var dir = new DirectoryInfo(BaseFolder);
                    var myFile = dir.GetFiles().OrderByDescending(f => f.LastWriteTime).FirstOrDefault();

                    if (myFile != null && myFile.Length > 0)
                    {
                        string filePath = myFile.FullName;
                        Bitmap finalBmp;
                        using (Bitmap tempBmp = new Bitmap(filePath)) { finalBmp = (Bitmap)tempBmp.Clone(); }

                        // [FIX] SUDAH BENAR: TIDAK ADA MIRROR DISINI

                        try { File.Delete(filePath); finalBmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg); } catch { }

                        if (imgResult.Image != null) imgResult.Image.Dispose();
                        imgResult.Image = finalBmp;
                        SessionPhotos[CurrentPhotoIndex] = filePath; // Simpan path foto

                        pnlPreviewOverlay.Visible = true;
                        pnlPreviewOverlay.BringToFront();
                        Form1_Resize(this, EventArgs.Empty);
                    }
                }));
            }
            catch { }
        }

        // --- BAGIAN LIVE VIEW ---
        private void MainCamera_LiveViewUpdated(Camera sender, Stream img)
        {
            if (pnlPreviewOverlay.Visible == false)
            {
                try
                {
                    this.Invoke((Action)delegate
                    {
                        if (liveViewPic.Image != null) liveViewPic.Image.Dispose();
                        Bitmap bmp = new Bitmap(img);

                        // [FIX] SUDAH BENAR: TIDAK ADA MIRROR DISINI

                        liveViewPic.Image = bmp;
                    });
                }
                catch { }
            }
        }

        // --- LOGIKA TOMBOL ULANGI / RESET ---
        private void BtnRetake_Click(object sender, EventArgs e)
        {
            // [FIX] SINKRONISASI TEKS: Harus "SELESAI / RESET" agar cocok dengan BtnNext
            if (btnRetake.Text == "SELESAI / RESET")
            {
                StartNewSession(); // Mulai dari awal (Foto 1)
                btnRetake.Text = "Ulangi";
                btnNext.Visible = true;
                pnlPreviewOverlay.Visible = false;
                try { if (!MainCamera.IsLiveViewOn) MainCamera.StartLiveView(); } catch { }
                btnShutter.Visible = true;
                IsShooting = false;
            }
            else
            {
                // Kalau cuma ulangi 1 foto
                if (imgResult.Image != null) imgResult.Image.Dispose();
                imgResult.Image = null;
                SessionPhotos[CurrentPhotoIndex] = ""; // Hapus foto di memori
                pnlPreviewOverlay.Visible = false;
                try { if (!MainCamera.IsLiveViewOn) MainCamera.StartLiveView(); } catch { }
                btnShutter.Visible = true;
                IsShooting = false;
            }
        }

        // --- LOGIKA TOMBOL LANJUT ---
        private void BtnNext_Click(object sender, EventArgs e)
        {
            if ((DateTime.Now - _lastClickTime).TotalMilliseconds < 1000) return;
            _lastClickTime = DateTime.Now;

            if (imgResult.Image != null) imgResult.Image.Dispose();
            imgResult.Image = null;

            // [CEK APAKAH INI FOTO TERAKHIR?]
            // Jika TotalTakes = 2, maka:
            // Foto 1 (Index 0) -> 0 >= 1 (FALSE) -> Lanjut ke Else
            // Foto 2 (Index 1) -> 1 >= 1 (TRUE) -> Masuk ke PROSES
            if (CurrentPhotoIndex >= TotalTakes - 1)
            {
                // === FINAL PROCESSING ===
                pnlPreviewOverlay.Visible = false;
                lblCountdown.Text = "PROSES";
                lblCountdown.Visible = true;
                lblCountdown.BringToFront();
                Application.DoEvents();

                string outputFolder = @"C:\PB_RESULT";
                if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);
                string finalFile = null;

                try
                {
                    if (ActivePreset == null) ActivePreset = new PresetConfig();
                    finalFile = FrameProcessor.ProcessImage(SessionPhotos, ActivePreset, outputFolder);
                }
                catch (Exception ex) { MessageBox.Show("Error Proses: " + ex.Message); }

                lblCountdown.Visible = false;

                if (finalFile != null)
                {
                    using (var stream = new FileStream(finalFile, FileMode.Open, System.IO.FileAccess.Read))
                    {
                        imgResult.Image = Image.FromStream(stream);
                    }
                    pnlPreviewOverlay.Visible = true;
                    pnlPreviewOverlay.BringToFront();

                    btnNext.Visible = false; // Sembunyikan tombol lanjut
                    btnRetake.Text = "SELESAI / RESET"; // Ubah tombol ulangi jadi Reset

                    Form1_Resize(this, EventArgs.Empty);
                }
                else
                {
                    StartNewSession();
                }
            }
            else
            {
                // === LANJUT FOTO BERIKUTNYA ===
                CurrentPhotoIndex++;
                UpdateUI();
                pnlPreviewOverlay.Visible = false;
                try { if (!MainCamera.IsLiveViewOn) MainCamera.StartLiveView(); } catch { }
                btnShutter.Visible = true;
                IsShooting = false;
            }
        }

        // --- UI & UTILS LAINNYA (TIDAK BERUBAH) ---
        private void UpdateUI() { if (lblPhotoCount != null) lblPhotoCount.Text = (CurrentPhotoIndex + 1).ToString(); }
        private void BtnSettings_Click(object sender, EventArgs e) { FormSettings frm = new FormSettings(); frm.ShowDialog(); LoadSettings(); }
        private void MakeButtonRound(Button btn) { try { GraphicsPath path = new GraphicsPath(); path.AddEllipse(0, 0, btn.Width, btn.Height); btn.Region = new Region(path); btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0; } catch { } }
        protected override void OnFormClosing(FormClosingEventArgs e) { try { if (MainCamera != null) MainCamera.Dispose(); if (CameraAPI != null) CameraAPI.Dispose(); } catch { } Environment.Exit(0); }
        private void label2_Click(object sender, EventArgs e) { }
        private void btnNext_Click_1(object sender, EventArgs e) { BtnNext_Click(sender, e); }
        private void liveViewPic_Click(object sender, EventArgs e) { }
        private void liveViewPic_Resize(object sender, EventArgs e) { Form1_Resize(sender, e); }

        private void BtnGoToMain_Click(object sender, EventArgs e)
        {
            if (MainCamera == null || !MainCamera.SessionOpen) { MessageBox.Show("Kamera Belum Konek!"); return; }
            this.FormBorderStyle = FormBorderStyle.None; this.WindowState = FormWindowState.Maximized;
            pnlSetup.Visible = false; pnlMain.Visible = true; pnlMain.BringToFront();
            try { if (!MainCamera.IsLiveViewOn) MainCamera.StartLiveView(); } catch { }
            if (ActivePreset == null) LoadSettings();
            StartNewSession(); btnShutter.Visible = true; Form1_Resize(this, EventArgs.Empty);
            CheckBattery();
        }

        private void LoadSettings()
        {
            try
            {
                string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoboothApp");
                string userSettings = Path.Combine(appDataFolder, "settings.json");
                string defaultSettings = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                string jsonToLoad = "";

                if (File.Exists(userSettings)) jsonToLoad = File.ReadAllText(userSettings);
                else if (File.Exists(defaultSettings)) jsonToLoad = File.ReadAllText(defaultSettings);

                if (!string.IsNullOrEmpty(jsonToLoad)) CurrentConfig = JsonConvert.DeserializeObject<AppConfig>(jsonToLoad);

                if (CurrentConfig.Presets != null && CurrentConfig.Presets.Count > 0)
                {
                    var lastActive = CurrentConfig.Presets.FirstOrDefault(p => p.PresetName == CurrentConfig.ActivePresetName);
                    if (lastActive != null) ApplyPreset(lastActive);
                    else ApplyPreset(CurrentConfig.Presets[0]);
                }
                else
                {
                    lblPresetName.Text = "Belum Ada Preset";
                    TotalTakes = 2;
                }
            }
            catch (Exception ex) { MessageBox.Show("Gagal Load Settings: " + ex.Message); }
        }

        private void ApplyPreset(PresetConfig preset)
        {
            if (preset == null) return;
            ActivePreset = preset;
            lblPresetName.Text = preset.PresetName;
            StartNewSession(); // Penting: Ini akan set TotalTakes sesuai preset
        }

        private void LblPresetName_Click(object sender, EventArgs e)
        {
            if (CurrentConfig.Presets == null || CurrentConfig.Presets.Count == 0) return;
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.BackColor = Color.White; menu.Font = new Font("Poppins", 10, FontStyle.Regular); menu.ShowImageMargin = false;
            foreach (var p in CurrentConfig.Presets)
            {
                string text = p.PresetName + $" ({p.SlotCount} Pose)";
                if (ActivePreset != null && ActivePreset.PresetName == p.PresetName) text = "✔ " + text;
                var item = menu.Items.Add(text);
                item.Click += (s, ev) =>
                {
                    ApplyPreset(p);
                    CurrentConfig.ActivePresetName = p.PresetName;
                    string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoboothApp");
                    if (!Directory.Exists(appDataFolder)) Directory.CreateDirectory(appDataFolder);
                    File.WriteAllText(Path.Combine(appDataFolder, "settings.json"), JsonConvert.SerializeObject(CurrentConfig, Formatting.Indented));
                };
            }
            menu.Show(lblPresetName, 0, lblPresetName.Height);
        }

        private void BtnLogin_Click(object sender, EventArgs e) { string pass = string.IsNullOrEmpty(CurrentConfig.AppPassword) ? "ADMIN123" : CurrentConfig.AppPassword; if (txtToken.Text == pass) { pnlLogin.Visible = false; pnlSetup.Visible = true; pnlSetup.BringToFront(); } else MessageBox.Show("Password Salah!"); }
        private void RefreshCameraList() { try { var cameras = CameraAPI.GetCameraList(); if (cmbCameras != null) { cmbCameras.Items.Clear(); foreach (var cam in cameras) cmbCameras.Items.Add(cam.DeviceName); if (cmbCameras.Items.Count > 0) cmbCameras.SelectedIndex = 0; } } catch { } }
        private void BtnConnect_Click(object sender, EventArgs e) { try { var cameras = CameraAPI.GetCameraList(); if (cameras.Count > 0) { MainCamera = cameras[0]; MainCamera.OpenSession(); MainCamera.LiveViewUpdated += MainCamera_LiveViewUpdated; MainCamera.DownloadReady += MainCamera_DownloadReady; MainCamera.StateChanged += MainCamera_StateChanged; MainCamera.SetSetting(PropertyID.SaveTo, (uint)2); MainCamera.SetCapacity(4096, int.MaxValue); MessageBox.Show("Kamera Terhubung!"); } } catch (Exception ex) { MessageBox.Show("Gagal Connect: " + ex.Message); } }
        private void BtnTestLiveView_Click(object sender, EventArgs e) { if (MainCamera != null && MainCamera.SessionOpen) { try { MainCamera.StartLiveView(); MessageBox.Show("Live View ON!"); } catch (Exception ex) { MessageBox.Show("Error LV: " + ex.Message); } } else MessageBox.Show("Connect Kamera Dulu!"); }

        // --- STYLING (SAMA) ---
        private void StyleLoginPanel() { pnlLogin.BackColor = Color.White; Label lblTitle = pnlLogin.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblTitleCustom"); if (lblTitle == null) { lblTitle = new Label(); lblTitle.Name = "lblTitleCustom"; lblTitle.Text = "LOGIN"; lblTitle.Font = new Font("Poppins", 20, FontStyle.Bold); lblTitle.ForeColor = colorNavy; lblTitle.AutoSize = true; pnlLogin.Controls.Add(lblTitle); } Label lblSub = pnlLogin.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblSubCustom"); if (lblSub == null) { lblSub = new Label(); lblSub.Name = "lblSubCustom"; lblSub.Text = "Masukan Token Sesi"; lblSub.Font = new Font("Poppins", 9, FontStyle.Regular); lblSub.ForeColor = Color.Gray; lblSub.AutoSize = true; pnlLogin.Controls.Add(lblSub); } if (!pnlLogin.Controls.Contains(btnShowPass)) { btnShowPass.Text = "👁"; btnShowPass.Font = new Font("Segoe UI", 12, FontStyle.Regular); btnShowPass.Size = new System.Drawing.Size(45, 35); btnShowPass.FlatStyle = FlatStyle.Flat; btnShowPass.FlatAppearance.BorderSize = 1; btnShowPass.FlatAppearance.BorderColor = Color.LightGray; btnShowPass.BackColor = Color.White; btnShowPass.ForeColor = colorNavy; btnShowPass.Cursor = Cursors.Hand; btnShowPass.Click += (s, e) => { isPassVisible = !isPassVisible; TextBox txt = pnlLogin.Controls.OfType<TextBox>().FirstOrDefault(); if (txt != null) { txt.PasswordChar = isPassVisible ? '\0' : '●'; btnShowPass.BackColor = isPassVisible ? Color.AliceBlue : Color.White; } }; pnlLogin.Controls.Add(btnShowPass); } foreach (Control c in pnlLogin.Controls) { if (c is Label && c.Name != "lblTitleCustom" && c.Name != "lblSubCustom") c.Visible = false; if (c is TextBox txt) { txt.BackColor = colorInputBg; txt.ForeColor = Color.Black; txt.BorderStyle = BorderStyle.FixedSingle; txt.Font = new Font("Poppins", 12, FontStyle.Regular); txt.Size = new System.Drawing.Size(300, 35); txt.PasswordChar = '●'; txt.TextAlign = HorizontalAlignment.Left; } if (c is Button btn) { if (btn == btnShowPass) continue; StyleBoxButton(btn, colorNavy, Color.White); btn.Font = new Font("Poppins", 10, FontStyle.Bold); btn.Size = new System.Drawing.Size(300, 45); btn.Text = "MASUK"; } } }
        private void StyleSetupPanel() { pnlSetup.BackColor = Color.White; foreach (Control c in pnlSetup.Controls) { if (c is Label) { c.ForeColor = colorNavy; c.Font = new Font("Poppins", 10, FontStyle.Bold); } else if (c is ComboBox cmb) { cmb.BackColor = colorInputBg; cmb.FlatStyle = FlatStyle.Flat; cmb.Font = new Font("Poppins", 10, FontStyle.Regular); cmb.Size = new System.Drawing.Size(300, 30); } else if (c is Button btn) { if (btn.Name.Contains("Main")) { StyleBoxButton(btn, Color.SeaGreen, Color.White); } else { StyleBoxButton(btn, colorNavy, Color.White); } btn.Font = new Font("Poppins", 9, FontStyle.Regular); btn.Size = new System.Drawing.Size(300, 40); } } }
        private void StyleBoxButton(Button btn, Color bg, Color text) { btn.BackColor = bg; btn.ForeColor = text; btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0; int radius = 10; GraphicsPath path = new GraphicsPath(); path.AddArc(0, 0, radius, radius, 180, 90); path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90); path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90); path.AddArc(0, btn.Height - radius, radius, radius, 90, 90); path.CloseFigure(); btn.Region = new Region(path); }
        private void StyleRoundButton(Button btn, Color bg, Color text) { btn.BackColor = bg; btn.ForeColor = text; btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0; GraphicsPath path = new GraphicsPath(); path.AddEllipse(0, 0, btn.Width, btn.Height); btn.Region = new Region(path); }
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (pnlLogin.Visible) { pnlLogin.Size = new System.Drawing.Size(450, 400); pnlLogin.Left = (this.ClientSize.Width - pnlLogin.Width) / 2; pnlLogin.Top = (this.ClientSize.Height - pnlLogin.Height) / 2; Label lTitle = pnlLogin.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblTitleCustom"); Label lSub = pnlLogin.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblSubCustom"); TextBox txt = pnlLogin.Controls.OfType<TextBox>().FirstOrDefault(); Button btnMasuk = pnlLogin.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "MASUK"); int startY = 80; int centerX = pnlLogin.Width / 2; if (lTitle != null) lTitle.Location = new System.Drawing.Point(centerX - (lTitle.Width / 2), startY); if (lSub != null) lSub.Location = new System.Drawing.Point(centerX - (lSub.Width / 2), startY + 50); if (txt != null) { txt.Location = new System.Drawing.Point(centerX - (txt.Width / 2) - 25, startY + 90); btnShowPass.Location = new System.Drawing.Point(txt.Right + 5, txt.Top); btnShowPass.Height = txt.Height; } if (btnMasuk != null) btnMasuk.Location = new System.Drawing.Point(centerX - (btnMasuk              .Width / 2), startY + 150); }
            if (pnlSetup.Visible) { pnlSetup.Left = (this.ClientSize.Width - pnlSetup.Width) / 2; pnlSetup.Top = (this.ClientSize.Height - pnlSetup.Height) / 2; int y = 50; foreach (Control c in pnlSetup.Controls) { c.Left = (pnlSetup.Width - c.Width) / 2; c.Top = y; y += c.Height + 20; } }
            if (pnlMain.Visible && liveViewPic != null) { double cameraRatio = 1.5; double screenRatio = (double)this.ClientSize.Width / this.ClientSize.Height; int newWidth, newHeight; if (screenRatio > cameraRatio) { newWidth = this.ClientSize.Width; newHeight = (int)(newWidth / cameraRatio); } else { newHeight = this.ClientSize.Height; newWidth = (int)(newHeight * cameraRatio); } liveViewPic.Size = new System.Drawing.Size(newWidth, newHeight); int picLeft = (this.ClientSize.Width - liveViewPic.Width) / 2; int picTop = (this.ClientSize.Height - liveViewPic.Height) / 2; liveViewPic.Left = picLeft; liveViewPic.Top = picTop; int margin = 40; if (lblPresetName != null) lblPresetName.Location = new System.Drawing.Point(Math.Abs(picLeft) + margin, Math.Abs(picTop) + margin); if (lblPhotoCount != null) lblPhotoCount.Location = new System.Drawing.Point(Math.Abs(picLeft) + this.ClientSize.Width - lblPhotoCount.Width - margin, Math.Abs(picTop) + margin); if (btnSettings != null) btnSettings.Location = new System.Drawing.Point(lblPhotoCount.Left - btnSettings.Width - 20, Math.Abs(picTop) + margin - 10); if (lblCountdown != null) { int cx = Math.Abs(picLeft) + (this.ClientSize.Width / 2); int cy = Math.Abs(picTop) + (this.ClientSize.Height / 2); lblCountdown.Location = new System.Drawing.Point(cx - (lblCountdown.Width / 2), cy - (lblCountdown.Height / 2)); } if (btnShutter != null) { int cx = Math.Abs(picLeft) + (this.ClientSize.Width / 2); int by = Math.Abs(picTop) + this.ClientSize.Height; btnShutter.Location = new System.Drawing.Point(cx - (btnShutter.Width / 2), by - btnShutter.Height - 80); } if (btnReconnect != null && lblBattery != null) { btnReconnect.Location = new System.Drawing.Point(Math.Abs(picLeft) + this.ClientSize.Width - btnReconnect.Width - margin, Math.Abs(picTop) + this.ClientSize.Height - btnReconnect.Height - margin); lblBattery.Location = new System.Drawing.Point(btnReconnect.Left + (btnReconnect.Width / 2) - (lblBattery.Width / 2), btnReconnect.Top - lblBattery.Height - 5); } }
            if (pnlPreviewOverlay != null) { pnlPreviewOverlay.Size = this.ClientSize; pnlPreviewOverlay.Location = new System.Drawing.Point(0, 0); if (imgResult != null) { int maxW = (int)(this.ClientSize.Width * 0.80); int maxH = (int)(this.ClientSize.Height * 0.70); imgResult.Size = new System.Drawing.Size(maxW, maxH); imgResult.Left = (this.ClientSize.Width - imgResult.Width) / 2; imgResult.Top = (this.ClientSize.Height - imgResult.Height) / 2 - 50; } if (btnRetake != null && btnNext != null && imgResult != null) { StyleBoxButton(btnRetake, colorNavy, Color.White); StyleBoxButton(btnNext, colorNavy, Color.White); int btnY = imgResult.Bottom + 30; int gap = 40; int centerX = this.ClientSize.Width / 2; btnRetake.Location = new System.Drawing.Point(centerX - btnRetake.Width - (gap / 2), btnY); btnNext.Location = new System.Drawing.Point(centerX + (gap / 2), btnY); btnRetake.BringToFront(); btnNext.BringToFront(); } }
        }
    }
}