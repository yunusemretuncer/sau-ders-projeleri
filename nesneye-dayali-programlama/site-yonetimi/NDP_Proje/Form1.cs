namespace NDP_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] dosyalar = {
                "Mekan.txt",
                "Data.txt",
                "Odeme.txt",
                "HavuzKul.txt",
                "Fitness.txt"
            };

            foreach (string dosya in dosyalar)
            {
                if (File.Exists(dosya))
                {
                    try
                    {
                        File.Delete(dosya);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"'{dosya}' silinemedi: {ex.Message}");
                    }
                }
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Silinecek dosyalar
            string[] dosyalar = {
                "Mekan.txt",
                "Data.txt",
                "Odeme.txt",
                "HavuzKul.txt",
                "Fitness.txt"
            };

            foreach (string dosya in dosyalar)
            {
                if (File.Exists(dosya))
                {
                    try
                    {
                        File.Delete(dosya);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"'{dosya}' silinemedi: {ex.Message}");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Kullanma_menu yeniForm = new Kullanma_menu();
            yeniForm.Show();
        }

        private void Mekan_b_Click(object sender, EventArgs e)
        {
            Mekan_menu yeniForm = new Mekan_menu();
            yeniForm.Show();
        }

        private void Kisi_b_Click(object sender, EventArgs e)
        {
            Kisi_menu yeniForm = new Kisi_menu();
            yeniForm.Show();
        }

        private void Odeme_b_Click(object sender, EventArgs e)
        {
            Odeme_menu yeniForm = new Odeme_menu();
            yeniForm.Show();
        }
    }
}
