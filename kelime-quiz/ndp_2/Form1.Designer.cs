namespace ndp_2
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
            comboBoxDictionaries = new ComboBox();
            btnLoad = new Button();
            btnStart = new Button();
            cikis = new Button();
            SuspendLayout();
            // 
            // comboBoxDictionaries
            // 
            comboBoxDictionaries.FormattingEnabled = true;
            comboBoxDictionaries.Location = new Point(12, 12);
            comboBoxDictionaries.Name = "comboBoxDictionaries";
            comboBoxDictionaries.Size = new Size(322, 23);
            comboBoxDictionaries.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(40, 79);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Yükle";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click_1;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(148, 79);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 2;
            btnStart.Text = "Başla";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click_1;
            // 
            // cikis
            // 
            cikis.Location = new Point(259, 79);
            cikis.Name = "cikis";
            cikis.Size = new Size(75, 23);
            cikis.TabIndex = 3;
            cikis.Text = "cikis";
            cikis.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(359, 124);
            Controls.Add(cikis);
            Controls.Add(btnStart);
            Controls.Add(btnLoad);
            Controls.Add(comboBoxDictionaries);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBoxDictionaries;
        private Button btnLoad;
        private Button btnStart;
        private Button cikis;
    }
}
