namespace NDP_Proje
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Mekan_b = new Button();
            Kisi_b = new Button();
            Odeme_b = new Button();
            Kullanma_b = new Button();
            SuspendLayout();
            // 
            // Mekan_b
            // 
            Mekan_b.Location = new Point(12, 150);
            Mekan_b.Name = "Mekan_b";
            Mekan_b.Size = new Size(142, 23);
            Mekan_b.TabIndex = 0;
            Mekan_b.Text = "Mekan Menusu";
            Mekan_b.UseVisualStyleBackColor = true;
            Mekan_b.Click += Mekan_b_Click;
            // 
            // Kisi_b
            // 
            Kisi_b.Location = new Point(180, 150);
            Kisi_b.Name = "Kisi_b";
            Kisi_b.Size = new Size(142, 23);
            Kisi_b.TabIndex = 1;
            Kisi_b.Text = "Kisi Menusu";
            Kisi_b.UseVisualStyleBackColor = true;
            Kisi_b.Click += Kisi_b_Click;
            // 
            // Odeme_b
            // 
            Odeme_b.Location = new Point(345, 150);
            Odeme_b.Name = "Odeme_b";
            Odeme_b.Size = new Size(142, 23);
            Odeme_b.TabIndex = 2;
            Odeme_b.Text = "Odeme Menusu";
            Odeme_b.UseVisualStyleBackColor = true;
            Odeme_b.Click += Odeme_b_Click;
            // 
            // Kullanma_b
            // 
            Kullanma_b.Location = new Point(515, 150);
            Kullanma_b.Name = "Kullanma_b";
            Kullanma_b.Size = new Size(142, 23);
            Kullanma_b.TabIndex = 3;
            Kullanma_b.Text = "Kullanma Menusu";
            Kullanma_b.UseVisualStyleBackColor = true;
            Kullanma_b.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(669, 317);
            Controls.Add(Kullanma_b);
            Controls.Add(Odeme_b);
            Controls.Add(Kisi_b);
            Controls.Add(Mekan_b);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button Mekan_b;
        private Button Kisi_b;
        private Button Odeme_b;
        private Button Kullanma_b;
    }
}
