namespace NDP_Proje
{
    partial class Kullanma_menu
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
            Yazdır = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            SuspendLayout();
            // 
            // Yazdır
            // 
            Yazdır.BackColor = SystemColors.ControlLightLight;
            Yazdır.Location = new Point(105, 160);
            Yazdır.Name = "Yazdır";
            Yazdır.Size = new Size(75, 23);
            Yazdır.TabIndex = 0;
            Yazdır.Text = "Yazdır";
            Yazdır.UseVisualStyleBackColor = false;
            Yazdır.Click += Yazdır_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(132, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 20);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 3;
            label1.Text = "TC";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(132, 67);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 70);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 8;
            label4.Text = "Mekan İD";
            label4.Click += label4_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(60, 115);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(59, 19);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Havuz";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(170, 115);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(62, 19);
            checkBox2.TabIndex = 10;
            checkBox2.Text = "Fitness";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // Kullanma_menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(304, 232);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(Yazdır);
            Name = "Kullanma_menu";
            Text = "Kullanma_menu";
            Load += Kullanma_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Yazdır;
        private TextBox textBox1;
        private Label label1;
        private TextBox textBox2;
        private Label label4;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
    }
}