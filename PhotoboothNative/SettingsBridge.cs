using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PhotoboothNative
{
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [ComVisible(true)]
    public class SettingsBridge
    {
        private FormSettings _form;

        public SettingsBridge(FormSettings form)
        {
            _form = form;
        }

        // 1. FUNGSI LOAD CONFIG (BACA DARI APPDATA DULU)
        public string LoadConfig()
        {
            try
            {
                // Cek AppData (User Settings)
                string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoboothApp");
                string userSettings = Path.Combine(appDataFolder, "settings.json");

                if (File.Exists(userSettings))
                {
                    return File.ReadAllText(userSettings);
                }

                // Cek Program Files (Default Settings bawaan Installer)
                string defaultSettings = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                if (File.Exists(defaultSettings))
                {
                    return File.ReadAllText(defaultSettings);
                }
            }
            catch { }
            return "{}"; // Return kosong jika tidak ada
        }

        // 2. FUNGSI SAVE CONFIG (SIMPAN KE APPDATA)
        public void SaveConfig(string json)
        {
            try
            {
                // ARAHKAN KE FOLDER USER (APPDATA) AGAR TIDAK DI-BLOKIR WINDOWS
                string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PhotoboothApp");

                if (!Directory.Exists(appDataFolder)) Directory.CreateDirectory(appDataFolder);

                string savePath = Path.Combine(appDataFolder, "settings.json");
                File.WriteAllText(savePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Simpan Config: " + ex.Message);
            }
        }

        // 3. GET ASSET FILES (BACA ISI C:\PB_ASSETS)
        public string GetAssetFiles()
        {
            try
            {
                string path = @"C:\PB_ASSETS";
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);

                var files = Directory.GetFiles(path, "*.png");
                // Ambil nama filenya saja
                for (int i = 0; i < files.Length; i++) files[i] = Path.GetFileName(files[i]);

                return Newtonsoft.Json.JsonConvert.SerializeObject(files);
            }
            catch { return "[]"; }
        }

        // 4. [BARU] UPLOAD FRAME (COPY OTOMATIS KE C:\PB_ASSETS)
        public string UploadFrame()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.png;*.jpg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string targetFolder = @"C:\PB_ASSETS";
                        if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

                        string fileName = Path.GetFileName(ofd.FileName);
                        string destPath = Path.Combine(targetFolder, fileName);

                        // Copy file ke folder aset sistem
                        File.Copy(ofd.FileName, destPath, true);

                        return destPath; // Kembalikan path baru
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal Copy Frame: " + ex.Message);
                    }
                }
            }
            return null;
        }

        // 5. SELECT FILE BIASA (UNTUK SCREENSAVER DLL)
        public string SelectFile(string filter)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = filter;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    return ofd.FileName;
                }
            }
            return null;
        }
    }
}