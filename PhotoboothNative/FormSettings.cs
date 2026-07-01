using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows.Forms;

namespace PhotoboothNative
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();

            // Panggil fungsi inisialisasi browser
            InitializeAsync();

            this.Text = "PHOTOBOOTH SETTINGS";
            this.StartPosition = FormStartPosition.CenterScreen; // Biar muncul di tengah
        }

        private async void InitializeAsync()
        {
            try
            {
                // 1. Pastikan folder aset ada dulu
                string assetsPath = @"C:\PB_ASSETS";
                if (!Directory.Exists(assetsPath)) Directory.CreateDirectory(assetsPath);

                // ================================================================
                // [PERBAIKAN UTAMA: FIX ACCESS DENIED / LAYAR PUTIH]
                // Kita pindahkan folder Cache/User Data ke AppData Local
                // ================================================================
                string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Photobooth_WebView2");

                // Pastikan folder cache ada
                Directory.CreateDirectory(userDataFolder);

                // Buat Environment WebView2 dengan lokasi cache yang aman
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);

                // Inisialisasi WebView2 menggunakan environment tersebut
                await webViewEditor.EnsureCoreWebView2Async(env);
                // ================================================================


                // 2. --- MAPPING FOLDER KE DOMAIN PALSU ---
                // Ini membuat browser menganggap "C:\PB_ASSETS" adalah website "https://pb.assets"
                webViewEditor.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "pb.assets",              // Nama domain palsu
                    assetsPath,               // Folder fisik di komputer
                    CoreWebView2HostResourceAccessKind.Allow
                );

                // 3. Hubungkan Jembatan C# ke JS
                webViewEditor.CoreWebView2.AddHostObjectToScript("bridge", new SettingsBridge(this));

                // 4. Buka File HTML Editor (Dari folder editor/index.html)
                string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "editor", "index.html");

                // Cek jika file html ada
                if (File.Exists(htmlPath))
                {
                    webViewEditor.Source = new Uri(htmlPath);
                }
                else
                {
                    MessageBox.Show("File HTML tidak ditemukan di: " + htmlPath);
                }

                // 5. Matikan Klik Kanan (biar gak kelihatan menu browser)
                webViewEditor.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;

                // Matikan Zooming (biar tampilan fix)
                webViewEditor.CoreWebView2.Settings.IsZoomControlEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Memuat Settings: " + ex.Message);
            }
        }
    }
}