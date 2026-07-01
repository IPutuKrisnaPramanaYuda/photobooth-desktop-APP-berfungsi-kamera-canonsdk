using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace PhotoboothNative
{
    // ==========================================
    // BAGIAN 1: STRUKTUR DATA (DATA MODEL)
    // ==========================================

    // 1. Data untuk Satu Kotak Foto (Koordinat)
    public class PhotoSlot
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Angle { get; set; } // Rotasi (0, 90, 180, 270)
    }

    // 2. Data untuk Satu Jenis Frame (PRESET)
    // Contoh: "Wisuda 2 Foto", "Wedding 4 Foto"
    public class PresetConfig
    {
        public string PresetName { get; set; } = "Untitled Preset";
        public string FramePath { get; set; } = ""; // Lokasi file frame.png
        public int SlotCount { get; set; } = 2;     // Jumlah foto (1, 2, 4, 6)
        public List<PhotoSlot> Slots { get; set; } = new List<PhotoSlot>();
    }

    // 3. Settingan Global Aplikasi (Disimpan di settings.json)
    public class AppConfig
    {
        public string AppPassword { get; set; } = "ADMIN123";
        public string SelectedFont { get; set; } = "Segoe UI";
        public string OutputPath { get; set; } = @"C:\PB_RESULT";

        // --- TAMBAHKAN BARIS INI DISINI ---
        public int CountdownDuration { get; set; } = 5;
        // ----------------------------------

        // --- Screensaver ---
        public bool EnableScreensaver { get; set; } = false;
        public string ScreensaverPath { get; set; } = "";
        public int ScreensaverTimeout { get; set; } = 10;

        // --- DAFTAR SEMUA PRESET ---
        public List<PresetConfig> Presets { get; set; } = new List<PresetConfig>();

        // Preset mana yang sedang aktif dipakai sekarang?
        public string ActivePresetName { get; set; } = "";
    }

    // ==========================================
    // BAGIAN 2: MESIN PEMROSES GAMBAR
    // ==========================================

    public static class FrameProcessor
    {
        // Fungsi ini sekarang menerima 'PresetConfig' (bukan PhotoboothSettings lagi)
        public static string ProcessImage(List<string> takenPhotos, PresetConfig preset, string outputFolder)
        {
            try
            {
                // 1. Validasi Dasar
                if (preset == null) throw new Exception("Preset kosong/null.");
                if (!File.Exists(preset.FramePath)) throw new Exception($"File Frame tidak ditemukan: {preset.FramePath}");
                if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);

                // 2. Buka Frame Utama (Kanvas)
                using (Bitmap frameImage = new Bitmap(preset.FramePath))
                {
                    // Buat Kanvas Kosong sebesar Frame
                    using (Bitmap resultCanvas = new Bitmap(frameImage.Width, frameImage.Height))
                    using (Graphics g = Graphics.FromImage(resultCanvas))
                    {
                        // Setting Kualitas Tinggi (High Quality Rendering)
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.CompositingQuality = CompositingQuality.HighQuality;

                        // A. GAMBAR FOTO USER DULU (LAYER BELAKANG)
                        // Kita loop sesuai jumlah slot yang ada di Preset
                        for (int i = 0; i < preset.Slots.Count; i++)
                        {
                            // Pastikan fotonya ada (User sudah foto)
                            if (i < takenPhotos.Count && File.Exists(takenPhotos[i]))
                            {
                                var slot = preset.Slots[i];

                                using (Bitmap originalPhoto = new Bitmap(takenPhotos[i]))
                                {
                                    // Tempel foto user sesuai koordinat X, Y, Width, Height dari Preset
                                    g.DrawImage(originalPhoto, slot.X, slot.Y, slot.Width, slot.Height);
                                }
                            }
                        }

                        // B. TIMPA DENGAN FRAME PNG (LAYER DEPAN)
                        // Frame harus PNG Transparan
                        g.DrawImage(frameImage, 0, 0, frameImage.Width, frameImage.Height);

                        // 3. SIMPAN HASIL AKHIR
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string finalFilename = $"STRIP_{timestamp}.jpg";
                        string fullPath = Path.Combine(outputFolder, finalFilename);

                        resultCanvas.Save(fullPath, ImageFormat.Jpeg);

                        return fullPath; // Balikin alamat file yang sudah jadi
                    }
                }
            }
            catch (Exception ex)
            {
                // Kalau error, kasih tau kenapa
                // (Di Windows Form nanti bisa ditangkap pakai try-catch di UI)
                throw new Exception("Error FrameProcessor: " + ex.Message);
            }
        }
    }
}