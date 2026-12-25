namespace ndp_2
{
    partial class QuizForm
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
            lblWord = new Label();
            btnOption1 = new Button();
            btnOption2 = new Button();
            btnOption3 = new Button();
            btnOption4 = new Button();
            lblScore = new Label();
            lblProgress = new Label();
            SuspendLayout();
            // 
            // lblWord
            // 
            lblWord.AutoSize = true;
            lblWord.BackColor = SystemColors.ButtonShadow;
            lblWord.Location = new Point(140, 37);
            lblWord.Name = "lblWord";
            lblWord.Size = new Size(34, 15);
            lblWord.TabIndex = 0;
            lblWord.Text = "word";
            // 
            // btnOption1
            // 
            btnOption1.BackColor = SystemColors.ButtonFace;
            btnOption1.Location = new Point(12, 65);
            btnOption1.Name = "btnOption1";
            btnOption1.Size = new Size(127, 72);
            btnOption1.TabIndex = 1;
            btnOption1.Text = "button1";
            btnOption1.UseVisualStyleBackColor = false;
            btnOption1.Click += btnOption1_Click;
            // 
            // btnOption2
            // 
            btnOption2.BackColor = SystemColors.ButtonFace;
            btnOption2.Location = new Point(173, 65);
            btnOption2.Name = "btnOption2";
            btnOption2.Size = new Size(127, 72);
            btnOption2.TabIndex = 2;
            btnOption2.Text = "button2";
            btnOption2.UseVisualStyleBackColor = false;
            btnOption2.Click += btnOption2_Click;
            // 
            // btnOption3
            // 
            btnOption3.BackColor = SystemColors.ButtonFace;
            btnOption3.Location = new Point(12, 156);
            btnOption3.Name = "btnOption3";
            btnOption3.Size = new Size(127, 72);
            btnOption3.TabIndex = 3;
            btnOption3.Text = "button3";
            btnOption3.UseVisualStyleBackColor = false;
            btnOption3.Click += btnOption3_Click;
            // 
            // btnOption4
            // 
            btnOption4.BackColor = SystemColors.ButtonFace;
            btnOption4.Location = new Point(173, 156);
            btnOption4.Name = "btnOption4";
            btnOption4.Size = new Size(127, 72);
            btnOption4.TabIndex = 4;
            btnOption4.Text = "button4";
            btnOption4.UseVisualStyleBackColor = false;
            btnOption4.Click += btnOption4_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(25, 19);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(36, 15);
            lblScore.TabIndex = 5;
            lblScore.Text = "Score";
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(248, 19);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(52, 15);
            lblProgress.TabIndex = 6;
            lblProgress.Text = "Progress";
            // 
            // QuizForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(336, 249);
            Controls.Add(lblProgress);
            Controls.Add(lblScore);
            Controls.Add(btnOption4);
            Controls.Add(btnOption3);
            Controls.Add(btnOption2);
            Controls.Add(btnOption1);
            Controls.Add(lblWord);
            Name = "QuizForm";
            Text = "QuizForm";
            Load += QuizForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWord;
        private Button btnOption1;
        private Button btnOption2;
        private Button btnOption3;
        private Button btnOption4;
        private Label lblScore;
        private Label lblProgress;
    }
}