namespace NDP_Proje
{
    partial class Kisi_menu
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
            Ekle = new Button();
            Sil = new Button();
            Duzenle = new Button();
            Raporla = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            checkBox1 = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            checkBox2 = new CheckBox();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // Ekle
            // 
            Ekle.Location = new Point(115, 269);
            Ekle.Name = "Ekle";
            Ekle.Size = new Size(75, 23);
            Ekle.TabIndex = 0;
            Ekle.Text = "Ekle";
            Ekle.UseVisualStyleBackColor = true;
            Ekle.Click += Ekle_Click;
            // 
            // Sil
            // 
            Sil.Location = new Point(314, 269);
            Sil.Name = "Sil";
            Sil.Size = new Size(75, 23);
            Sil.TabIndex = 1;
            Sil.Text = "Sil";
            Sil.UseVisualStyleBackColor = true;
            Sil.Click += Sil_Click;
            // 
            // Duzenle
            // 
            Duzenle.Location = new Point(482, 269);
            Duzenle.Name = "Duzenle";
            Duzenle.Size = new Size(75, 23);
            Duzenle.TabIndex = 2;
            Duzenle.Text = "Duzenle";
            Duzenle.UseVisualStyleBackColor = true;
            Duzenle.Click += Duzenle_Click;
            // 
            // Raporla
            // 
            Raporla.Location = new Point(620, 269);
            Raporla.Name = "Raporla";
            Raporla.Size = new Size(75, 23);
            Raporla.TabIndex = 3;
            Raporla.Text = "Raporla";
            Raporla.UseVisualStyleBackColor = true;
            Raporla.Click += Raporla_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(133, 50);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(120, 23);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(133, 89);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 23);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(133, 134);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(120, 23);
            textBox3.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(133, 174);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(120, 23);
            textBox4.TabIndex = 7;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(62, 222);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(87, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Aile reisi mi";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 58);
            label1.Name = "label1";
            label1.Size = new Size(22, 15);
            label1.TabIndex = 9;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 92);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 10;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 137);
            label3.Name = "label3";
            label3.Size = new Size(21, 15);
            label3.TabIndex = 11;
            label3.Text = "TC";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 177);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 12;
            label4.Text = "Daireİd";
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(174, 222);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(79, 19);
            checkBox2.TabIndex = 13;
            checkBox2.Text = "Misafir mi";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(354, 53);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(341, 184);
            listBox1.TabIndex = 14;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // Kisi_menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 367);
            Controls.Add(listBox1);
            Controls.Add(checkBox2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(Raporla);
            Controls.Add(Duzenle);
            Controls.Add(Sil);
            Controls.Add(Ekle);
            Name = "Kisi_menu";
            Text = "Kisi_menu";
            Load += Kisi_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Ekle;
        private Button Sil;
        private Button Duzenle;
        private Button Raporla;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private CheckBox checkBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox checkBox2;
        private ListBox listBox1;
    }
}