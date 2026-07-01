namespace PhotoboothNative
{
    partial class FormSettings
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
            this.webViewEditor = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webViewEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // webViewEditor
            // 
            this.webViewEditor.AllowExternalDrop = true;
            this.webViewEditor.CreationProperties = null;
            this.webViewEditor.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webViewEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webViewEditor.Location = new System.Drawing.Point(0, 0);
            this.webViewEditor.Name = "webViewEditor";
            this.webViewEditor.Size = new System.Drawing.Size(800, 450);
            this.webViewEditor.TabIndex = 0;
            this.webViewEditor.ZoomFactor = 1D;
            // 
            // FormSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.webViewEditor);
            this.Name = "FormSettings";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.webViewEditor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webViewEditor;
    }
}