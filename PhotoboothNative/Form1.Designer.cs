namespace PhotoboothNative
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPresetName = new System.Windows.Forms.Label();
            this.lblPhotoCount = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnShutter = new System.Windows.Forms.Button();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.cmbCameras = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.pnlSetup = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGoToMain = new System.Windows.Forms.Button();
            this.btnTestLiveView = new System.Windows.Forms.Button();
            this.pnlPreviewOverlay = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnRetake = new System.Windows.Forms.Button();
            this.imgResult = new System.Windows.Forms.PictureBox();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.liveViewPic = new System.Windows.Forms.PictureBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlSetup.SuspendLayout();
            this.pnlPreviewOverlay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgResult)).BeginInit();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.liveViewPic)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPresetName
            // 
            this.lblPresetName.AutoSize = true;
            this.lblPresetName.BackColor = System.Drawing.Color.Transparent;
            this.lblPresetName.Font = new System.Drawing.Font("Adobe Fangsong Std R", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblPresetName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPresetName.Location = new System.Drawing.Point(33, 24);
            this.lblPresetName.Name = "lblPresetName";
            this.lblPresetName.Size = new System.Drawing.Size(119, 25);
            this.lblPresetName.TabIndex = 1;
            this.lblPresetName.Text = "PhotoBooth";
            // 
            // lblPhotoCount
            // 
            this.lblPhotoCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPhotoCount.AutoSize = true;
            this.lblPhotoCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPhotoCount.Font = new System.Drawing.Font("Adobe Fangsong Std R", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblPhotoCount.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPhotoCount.Location = new System.Drawing.Point(729, 19);
            this.lblPhotoCount.Name = "lblPhotoCount";
            this.lblPhotoCount.Size = new System.Drawing.Size(25, 25);
            this.lblPhotoCount.TabIndex = 2;
            this.lblPhotoCount.Text = "2";
            this.lblPhotoCount.Visible = false;
            // 
            // btnSettings
            // 
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.Location = new System.Drawing.Point(775, 12);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(53, 37);
            this.btnSettings.TabIndex = 3;
            this.btnSettings.Text = "⚙";
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnShutter
            // 
            this.btnShutter.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnShutter.BackColor = System.Drawing.Color.Transparent;
            this.btnShutter.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShutter.Location = new System.Drawing.Point(366, 395);
            this.btnShutter.Name = "btnShutter";
            this.btnShutter.Size = new System.Drawing.Size(80, 80);
            this.btnShutter.TabIndex = 4;
            this.btnShutter.UseVisualStyleBackColor = false;
            // 
            // lblCountdown
            // 
            this.lblCountdown.BackColor = System.Drawing.Color.Transparent;
            this.lblCountdown.Font = new System.Drawing.Font("Adobe Fangsong Std R", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblCountdown.Location = new System.Drawing.Point(3, 84);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(1507, 308);
            this.lblCountdown.TabIndex = 5;
            this.lblCountdown.Text = "5";
            this.lblCountdown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCountdown.Visible = false;
            // 
            // cmbCameras
            // 
            this.cmbCameras.FormattingEnabled = true;
            this.cmbCameras.Location = new System.Drawing.Point(315, 128);
            this.cmbCameras.Name = "cmbCameras";
            this.cmbCameras.Size = new System.Drawing.Size(192, 24);
            this.cmbCameras.TabIndex = 6;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(315, 178);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(192, 29);
            this.btnConnect.TabIndex = 8;
            this.btnConnect.Text = "Sambungkan";
            this.btnConnect.UseVisualStyleBackColor = true;
            // 
            // pnlSetup
            // 
            this.pnlSetup.Controls.Add(this.label2);
            this.pnlSetup.Controls.Add(this.btnGoToMain);
            this.pnlSetup.Controls.Add(this.btnTestLiveView);
            this.pnlSetup.Controls.Add(this.btnConnect);
            this.pnlSetup.Controls.Add(this.cmbCameras);
            this.pnlSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSetup.Location = new System.Drawing.Point(0, 0);
            this.pnlSetup.Name = "pnlSetup";
            this.pnlSetup.Size = new System.Drawing.Size(851, 513);
            this.pnlSetup.TabIndex = 3;
            this.pnlSetup.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(312, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Pilih Kamera";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnGoToMain
            // 
            this.btnGoToMain.Location = new System.Drawing.Point(315, 289);
            this.btnGoToMain.Name = "btnGoToMain";
            this.btnGoToMain.Size = new System.Drawing.Size(192, 41);
            this.btnGoToMain.TabIndex = 10;
            this.btnGoToMain.Text = "LANJUT KE PHOTOBOOTH";
            this.btnGoToMain.UseVisualStyleBackColor = true;
            // 
            // btnTestLiveView
            // 
            this.btnTestLiveView.Location = new System.Drawing.Point(315, 241);
            this.btnTestLiveView.Name = "btnTestLiveView";
            this.btnTestLiveView.Size = new System.Drawing.Size(192, 42);
            this.btnTestLiveView.TabIndex = 9;
            this.btnTestLiveView.Text = "Live View";
            this.btnTestLiveView.UseVisualStyleBackColor = true;
            // 
            // pnlPreviewOverlay
            // 
            this.pnlPreviewOverlay.Controls.Add(this.btnNext);
            this.pnlPreviewOverlay.Controls.Add(this.btnRetake);
            this.pnlPreviewOverlay.Controls.Add(this.imgResult);
            this.pnlPreviewOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreviewOverlay.Location = new System.Drawing.Point(0, 0);
            this.pnlPreviewOverlay.Name = "pnlPreviewOverlay";
            this.pnlPreviewOverlay.Size = new System.Drawing.Size(851, 513);
            this.pnlPreviewOverlay.TabIndex = 9;
            this.pnlPreviewOverlay.Visible = false;
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(517, 395);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(75, 46);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Lanjut";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click_1);
            // 
            // btnRetake
            // 
            this.btnRetake.Location = new System.Drawing.Point(215, 395);
            this.btnRetake.Name = "btnRetake";
            this.btnRetake.Size = new System.Drawing.Size(75, 46);
            this.btnRetake.TabIndex = 1;
            this.btnRetake.Text = "Ulangi";
            this.btnRetake.UseVisualStyleBackColor = true;
            // 
            // imgResult
            // 
            this.imgResult.BackColor = System.Drawing.Color.Transparent;
            this.imgResult.Location = new System.Drawing.Point(170, 24);
            this.imgResult.Name = "imgResult";
            this.imgResult.Size = new System.Drawing.Size(477, 347);
            this.imgResult.TabIndex = 0;
            this.imgResult.TabStop = false;
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.Color.White;
            this.pnlLogin.Controls.Add(this.label1);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.txtToken);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(851, 513);
            this.pnlLogin.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(282, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "MASUKKAN TOKEN SESI";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Black;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(265, 274);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(304, 43);
            this.btnLogin.TabIndex = 1;
            this.btnLogin.Text = "MASUK";
            this.btnLogin.UseVisualStyleBackColor = false;
            // 
            // txtToken
            // 
            this.txtToken.Location = new System.Drawing.Point(265, 213);
            this.txtToken.Name = "txtToken";
            this.txtToken.PasswordChar = '*';
            this.txtToken.Size = new System.Drawing.Size(304, 22);
            this.txtToken.TabIndex = 0;
            // 
            // liveViewPic
            // 
            this.liveViewPic.BackColor = System.Drawing.Color.Black;
            this.liveViewPic.Location = new System.Drawing.Point(0, 0);
            this.liveViewPic.Name = "liveViewPic";
            this.liveViewPic.Size = new System.Drawing.Size(851, 513);
            this.liveViewPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.liveViewPic.TabIndex = 0;
            this.liveViewPic.TabStop = false;
            this.liveViewPic.Click += new System.EventHandler(this.liveViewPic_Click);
            this.liveViewPic.Resize += new System.EventHandler(this.liveViewPic_Resize);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Controls.Add(this.lblPhotoCount);
            this.pnlMain.Controls.Add(this.lblPresetName);
            this.pnlMain.Controls.Add(this.btnSettings);
            this.pnlMain.Controls.Add(this.btnShutter);
            this.pnlMain.Controls.Add(this.lblCountdown);
            this.pnlMain.Controls.Add(this.liveViewPic);
            this.pnlMain.Controls.Add(this.pnlPreviewOverlay);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(851, 513);
            this.pnlMain.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 513);
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSetup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.pnlSetup.ResumeLayout(false);
            this.pnlSetup.PerformLayout();
            this.pnlPreviewOverlay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imgResult)).EndInit();
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.liveViewPic)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblPresetName;
        private System.Windows.Forms.Label lblPhotoCount;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnShutter;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.ComboBox cmbCameras;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Panel pnlSetup;
        private System.Windows.Forms.Button btnGoToMain;
        private System.Windows.Forms.Button btnTestLiveView;
        private System.Windows.Forms.Panel pnlPreviewOverlay;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnRetake;
        private System.Windows.Forms.PictureBox imgResult;
        private System.Windows.Forms.PictureBox liveViewPic;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label label2;
    }
}

