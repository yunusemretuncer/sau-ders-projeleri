using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NDP_Proje
{
    public partial class Kisi_menu : Form
    {
        public Kisi_menu()
        {
            InitializeComponent();
        }


        public (int binaNo, int daireNo, bool borcVarMi)? DaireyiKontrolEt(int daireId)
        {
            var satirlar = File.ReadAllLines("Mekan.txt");

            foreach (var satir in satirlar)
            {
                var parcalar = satir.Split(' ');
                if (parcalar.Length >= 5 && int.TryParse(parcalar[0], out int id))
                {
                    if (id == daireId && parcalar[1] == "Daire")
                    {
                        int binaNo = int.Parse(parcalar[2]);
                        int daireNo = int.Parse(parcalar[3]);
                        bool borcuVar = parcalar[4] == "var";
                        return (binaNo, daireNo, borcuVar);
                    }
                }
            }

            return null;
        }



        private void Ekle_Click(object sender, EventArgs e)
        {
            

            if (!int.TryParse(textBox4.Text, out int daireId))
            {
                MessageBox.Show("Geçerli bir Daire ID girin.");
                return;
            }

            var daireBilgi = DaireyiKontrolEt(daireId);

            if (daireBilgi == null)
            {
                MessageBox.Show("Girilen ID'ye ait bir daire bulunamadı.");
                return;
            }


            string ad = textBox1.Text.Trim();
            string soyad = textBox2.Text.Trim();
            string tc = textBox3.Text.Trim();
            bool reisMi = checkBox1.Checked;
            bool misafirMi = checkBox2.Checked;
            bool daireBorcu = daireBilgi.Value.borcVarMi;

            // Misafir mi değil mi kontrol et
            string misafirStr = misafirMi ? "Evet" : "Hayır";
            string reisStr = misafirMi ? "-" : (reisMi ? "Evet" : "Hayır"); // misafirlerde Reis olmaz
            string borcStr = daireBorcu ? "Var" : "Yok";

            string yeniSatir = $"{ad} {soyad} {tc} Misafir:{misafirStr} Reis:{reisStr} İd:{daireId} Bina:{daireBilgi.Value.binaNo} Daire:{daireBilgi.Value.daireNo} BorcuVarMi:{borcStr}";

            File.AppendAllText("Data.txt", yeniSatir + Environment.NewLine);
            MessageBox.Show("Kayıt başarıyla eklendi.");
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Enabled = !checkBox2.Checked;
            if (checkBox2.Checked) checkBox1.Checked = false;
        }

        private void Raporla_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (!File.Exists("Data.txt"))
            {
                MessageBox.Show("Kayıt bulunamadı.");
                return;
            }

            var satirlar = File.ReadAllLines("Data.txt");
            foreach (var satir in satirlar)
            {
                listBox1.Items.Add(satir);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            string[] parcalar = listBox1.SelectedItem.ToString().Split(' ');

            if (parcalar.Length >= 8)
            {
                textBox1.Text = parcalar[0]; // Ad
                textBox2.Text = parcalar[1]; // Soyad
                textBox3.Text = parcalar[2]; // TC
                checkBox2.Checked = parcalar[3].Contains("Evet"); // Misafir mi
                checkBox1.Checked = parcalar[4].Contains("Evet"); // Reis mi
                textBox4.Text = parcalar[5]; // Daire ID
            }
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçin.");
                return;
            }

            string silinecekSatir = listBox1.SelectedItem.ToString();
            var satirlar = File.ReadAllLines("Data.txt").ToList();

            satirlar.Remove(silinecekSatir);
            File.WriteAllLines("Data.txt", satirlar);

            MessageBox.Show("Kayıt silindi.");
            Raporla_Click(null, null); // yeniden listele
        }

        private void Duzenle_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Güncellemek için bir satır seçin.");
                return;
            }

            string eskiSatir = listBox1.SelectedItem.ToString();

            string ad = textBox1.Text.Trim();
            string soyad = textBox2.Text.Trim();
            string tc = textBox3.Text.Trim();
            bool misafirMi = checkBox2.Checked;
            bool reisMi = checkBox1.Checked;

            if (!int.TryParse(textBox4.Text, out int daireId))
            {
                MessageBox.Show("Geçerli daire ID girin.");
                return;
            }

            var daireBilgi = DaireyiKontrolEt(daireId);
            if (daireBilgi == null)
            {
                MessageBox.Show("Daire bulunamadı.");
                return;
            }

            string misafirStr = misafirMi ? "Evet" : "Hayır";
            string reisStr = misafirMi ? "-" : (reisMi ? "Evet" : "Hayır");

            string yeniSatir = $"{ad} {soyad} {tc} Misafir:{misafirStr} Reis:{reisStr} {daireId} {daireBilgi.Value.binaNo} {daireBilgi.Value.daireNo}";

            var satirlar = File.ReadAllLines("Data.txt").ToList();
            int index = satirlar.IndexOf(eskiSatir);
            if (index != -1)
            {
                satirlar[index] = yeniSatir;
                File.WriteAllLines("Data.txt", satirlar);
                MessageBox.Show("Kayıt güncellendi.");
                Raporla_Click(null, null); // yeniden listele
            }
            else
            {
                MessageBox.Show("Güncellenecek kayıt bulunamadı.");
            }
        }

        private void Kisi_menu_Load(object sender, EventArgs e)
        {

        }
    }
}
