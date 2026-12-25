
using KelimeEzberleme;


namespace ndp_2
{
    public partial class Form1 : Form
    {
        List<string> dictionaryFiles = new List<string>();
        List<Word> loadedWords = new List<Word>();
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var files = Directory.GetFiles(Application.StartupPath, "*.txt");

            foreach (var file in files)
            {
                dictionaryFiles.Add(file);
                comboBoxDictionaries.Items.Add(Path.GetFileNameWithoutExtension(file));
            }
        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            if (comboBoxDictionaries.SelectedIndex != -1)
            {
                string selectedFile = dictionaryFiles[comboBoxDictionaries.SelectedIndex];
                MessageBox.Show("Seçilen dosya yolu: " + selectedFile); // Dosya yolunu kontrol et

                loadedWords = DictionaryLoader.LoadWords(selectedFile);

                if (loadedWords != null)
                {
                    MessageBox.Show("Sözlük yüklendi!");
                    btnStart.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Sözlük yüklenemedi!");
                }
            }
        }
        private void btnStart_Click_1(object sender, EventArgs e)
        {
            QuizForm quizForm = new QuizForm(loadedWords);
            quizForm.Show();
            this.Hide();
        }
    }
}


