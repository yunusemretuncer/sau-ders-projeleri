namespace NDP_Proje
{
    partial class Mekan_menu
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
            Duzeltme = new Button();
            Listeleme = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // Ekle
            // 
            Ekle.Location = new Point(206, 204);
            Ekle.Name = "Ekle";
            Ekle.Size = new Size(75, 23);
            Ekle.TabIndex = 0;
            Ekle.Text = "Ekle";
            Ekle.UseVisualStyleBackColor = true;
            Ekle.Click += Ekle_Click;
            // 
            // Sil
            // 
            Sil.Location = new Point(375, 204);
            Sil.Name = "Sil";
            Sil.Size = new Size(75, 23);
            Sil.TabIndex = 1;
            Sil.Text = "Sil";
            Sil.UseVisualStyleBackColor = true;
            Sil.Click += Sil_Click;
            // 
            // Duzeltme
            // 
            Duzeltme.Location = new Point(501, 204);
            Duzeltme.Name = "Duzeltme";
            Duzeltme.Size = new Size(75, 23);
            Duzeltme.TabIndex = 2;
            Duzeltme.Text = "Duzeltme";
            Duzeltme.UseVisualStyleBackColor = true;
            Duzeltme.Click += Duzeltme_Click;
            // 
            // Listeleme
            // 
            Listeleme.Location = new Point(625, 204);
            Listeleme.Name = "Listeleme";
            Listeleme.Size = new Size(75, 23);
            Listeleme.TabIndex = 3;
            Listeleme.Text = "Listeleme";
            Listeleme.UseVisualStyleBackColor = true;
            Listeleme.Click += Listeleme_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Daire", "Havuz", "Fitness" });
            comboBox1.Location = new Point(181, 16);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 19);
            label1.Name = "label1";
            label1.Size = new Size(68, 15);
            label1.TabIndex = 5;
            label1.Text = "Mekan turu";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(181, 69);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 69);
            label2.Name = "label2";
            label2.Size = new Size(22, 15);
            label2.TabIndex = 7;
            label2.Text = "Ad";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(181, 113);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(121, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(181, 158);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(121, 23);
            textBox3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 116);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 10;
            label3.Text = "Bina No";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 166);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 11;
            label4.Text = "Daire No";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(375, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(357, 169);
            listBox1.TabIndex = 12;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // Mekan_menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 255);
            Controls.Add(listBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(Listeleme);
            Controls.Add(Duzeltme);
            Controls.Add(Sil);
            Controls.Add(Ekle);
            Name = "Mekan_menu";
            Text = "Mekan_menu";
            Load += Mekan_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Ekle;
        private Button Sil;
        private Button Duzeltme;
        private Button Listeleme;
        private ComboBox comboBox1;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label3;
        private Label label4;
        private ListBox listBox1;
    }
}