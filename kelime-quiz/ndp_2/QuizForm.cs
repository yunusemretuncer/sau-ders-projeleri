
using KelimeEzberleme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ndp_2
{
    public partial class QuizForm : Form
    {
        List<Word> words;
        Random rnd = new Random();
        int currentWordIndex = 0;
        int score = 0;
        bool answeredCorrectly = true;

        public QuizForm(List<Word> loadedWords)
        {
            InitializeComponent();
            words = new List<Word>(loadedWords);

        }


        private void QuizForm_Load(object sender, EventArgs e)
        {
            LoadNextQuestion();
        }
        private void LoadNextQuestion()
        {
            ResetButtonColors();

            if (currentWordIndex >= words.Count)
            {
                MessageBox.Show($"Tebrikler! Oyun bitti. Toplam puanınız: {score}");
                Application.Exit();
                return;
            }

            var currentWord = words[currentWordIndex];
            lblWord.Text = currentWord.English;

            var options = new List<string> { currentWord.Turkish };

            while (options.Count < 4)
            {
                var randomWord = words[rnd.Next(words.Count)];
                if (!options.Contains(randomWord.Turkish))
                {
                    options.Add(randomWord.Turkish);
                }
            }

            Shuffle(options);

            btnOption1.Text = options[0];
            btnOption2.Text = options[1];
            btnOption3.Text = options[2];
            btnOption4.Text = options[3];

            lblProgress.Text = $"{currentWordIndex + 1} / {words.Count}";
            lblScore.Text = $"Puan: {score}";
            answeredCorrectly = true;
        }

        private void ResetButtonColors()
        {
            btnOption1.BackColor = SystemColors.Control;
            btnOption2.BackColor = SystemColors.Control;
            btnOption3.BackColor = SystemColors.Control;
            btnOption4.BackColor = SystemColors.Control;
        }

        

        private void btnOption1_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var correctAnswer = words[currentWordIndex].Turkish;

            if (button.Text == correctAnswer)
            {
                if (answeredCorrectly)
                    score += 10;

                currentWordIndex++;
                LoadNextQuestion();
            }
            else
            {
                button.BackColor = Color.Red;
                answeredCorrectly = false;
               
            }
        }

        private void btnOption2_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var correctAnswer = words[currentWordIndex].Turkish;

            if (button.Text == correctAnswer)
            {
                if (answeredCorrectly)
                    score += 10;

                currentWordIndex++;
                LoadNextQuestion();
            }
            else
            {
                button.BackColor = Color.Red;
                answeredCorrectly = false;
                
            }
        }

        

        private void btnOption3_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var correctAnswer = words[currentWordIndex].Turkish;

            if (button.Text == correctAnswer)
            {
                if (answeredCorrectly)
                    score += 10;

                currentWordIndex++;
                LoadNextQuestion();
            }
            else
            {
                button.BackColor = Color.Red;
                answeredCorrectly = false;
                
            }
        }
        private void btnOption4_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var correctAnswer = words[currentWordIndex].Turkish;

            if (button.Text == correctAnswer)
            {
                if (answeredCorrectly)
                    score += 10;

                currentWordIndex++;
                LoadNextQuestion();
            }
            else
            {
                button.BackColor = Color.Red;
                answeredCorrectly = false;
               
            }
        }

        private void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

    }
}
