using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NDP_Proje
{
    public partial class Mekan_menu : Form
    {
        public Mekan_menu()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 1 || comboBox1.SelectedIndex == 2)
            {
                textBox1.ReadOnly = false;
            }
            else
            {
                textBox1.ReadOnly = true;
                textBox1.Text = ""; // Optional: clear text when disabling
            }

            if (comboBox1.SelectedIndex == 0)
            {
                textBox2.ReadOnly = false;
                textBox3.ReadOnly = false;
            }
            else
            {
                textBox2.ReadOnly = true;
                textBox2.Text = ""; // Optional: clear text when disabling

                textBox3.ReadOnly = true;
                textBox3.Text = ""; // Optional: clear text when disabling
            }
        }
        private int globalId;
        private void Ekle_Click(object sender, EventArgs e)
        {
            string secilenTur = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilenTur))
            {
                MessageBox.Show("Lütfen tür seçin.");
                return;
            }

            try
            {
                string satir = "";

                if (secilenTur == "Daire")
                {
                    if (!int.TryParse(textBox2.Text, out int binaNo) || !int.TryParse(textBox3.Text, out int daireNo))
                    {
                        MessageBox.Show("Lütfen geçerli bina ve daire numarası girin.");
                        return;
                    }

                    Daire d = new Daire()
                    {
                        Id = globalId++,
                        Tur = "Daire",
                        BinaNo = binaNo,
                        DaireNo = daireNo,
                        BorcuVarMi = false
                    };

                    string borcDurumu = d.BorcuVarMi ? "Var" : "Yok";
                    satir = $"{d.Id} {d.Tur} {d.BinaNo} {d.DaireNo} BorcVarMi:{borcDurumu}";
                }
                else if (secilenTur == "Fitness")
                {
                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Fitness için ad giriniz.");
                        return;
                    }

                    Fitness f = new Fitness()
                    {
                        Id = globalId++,
                        Tur = "Fitness",
                        Ad = textBox1.Text.Trim()
                    };

                    satir = $"{f.Id} {f.Tur} {f.Ad}";
                }
                else if (secilenTur == "Havuz")
                {
                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Havuz için ad giriniz.");
                        return;
                    }

                    Havuz h = new Havuz()
                    {
                        Id = globalId++,
                        Tur = "Havuz",
                        Ad = textBox1.Text.Trim()
                    };

                    satir = $"{h.Id} {h.Tur} {h.Ad}";
                }

                File.AppendAllText("Mekan.txt", satir + Environment.NewLine);
                MessageBox.Show($"{secilenTur} başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        private void Listeleme_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear(); // varsa eskiyi sil

            if (File.Exists("Mekan.txt"))
            {
                string[] satirlar = File.ReadAllLines("Mekan.txt");

                foreach (string satir in satirlar)
                {
                    listBox1.Items.Add(satir);
                }
            }
            else
            {
                MessageBox.Show("Mekan.txt bulunamadı.");
            }
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek için bir satır seçin.");
                return;
            }

            string seciliSatir = listBox1.SelectedItem.ToString();

            // Dosyadaki tüm satırları oku
            var satirlar = File.ReadAllLines("Mekan.txt").ToList();

            // Seçili satırı listeden çıkar
            satirlar.Remove(seciliSatir);

            // Dosyayı seçili satır olmadan tekrar yaz
            File.WriteAllLines("Mekan.txt", satirlar);

            // ListBox'u güncelle
            listBox1.Items.Remove(seciliSatir);

            MessageBox.Show("Kayıt başarıyla silindi.");
        }

        private void Mekan_menu_Load(object sender, EventArgs e)
        {
            globalId = 1; // default başlangıç

            if (File.Exists("Mekan.txt"))
            {
                var satirlar = File.ReadAllLines("Mekan.txt");
                int maxId = 0;

                foreach (var satir in satirlar)
                {

                    var parçalar = satir.Split(' ');

                    if (parçalar.Length > 0 && int.TryParse(parçalar[0], out int id))
                    {
                        if (id > maxId)
                            maxId = id;
                    }
                }

                globalId = maxId + 1;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            string satir = listBox1.SelectedItem.ToString();
            string[] parcalar = satir.Split(' ');

            if (parcalar.Length >= 3)
            {
                comboBox1.SelectedItem = parcalar[1];

                if (parcalar[1] == "Daire")
                {
                    textBox2.Text = parcalar[2]; // BinaNo
                    textBox3.Text = parcalar[3]; // DaireNo
                    textBox1.Text = ""; // Ad kullanılmaz
                }
                else
                {
                    textBox1.Text = parcalar[2]; // Ad
                    textBox2.Text = "";
                    textBox3.Text = "";
                }
            }
        }

        private void Duzeltme_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen güncellenecek satırı seçin.");
                return;
            }

            string eskiSatir = listBox1.SelectedItem.ToString();
            string[] eskiParcalar = eskiSatir.Split(' ');
            if (eskiParcalar.Length == 0 || !int.TryParse(eskiParcalar[0], out int id))
            {
                MessageBox.Show("ID okunamadı.");
                return;
            }

            string tur = comboBox1.SelectedItem?.ToString();
            string yeniSatir = "";

            if (tur == "Daire")
            {
                if (!int.TryParse(textBox2.Text, out int binaNo) || !int.TryParse(textBox3.Text, out int daireNo))
                {
                    MessageBox.Show("Lütfen geçerli bina ve daire numarası girin.");
                    return;
                }

                yeniSatir = $"{id} Daire {binaNo} {daireNo} Yok"; // borç sabit false gibi
            }
            else if (tur == "Fitness")
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Ad girin.");
                    return;
                }

                yeniSatir = $"{id} Fitness {textBox1.Text.Trim()}";
            }
            else if (tur == "Havuz")
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Ad girin.");
                    return;
                }

                yeniSatir = $"{id} Havuz {textBox1.Text.Trim()}";
            }

            // Dosyayı oku, eski satırı bul ve yeniyle değiştir
            var satirlar = File.ReadAllLines("Mekan.txt").ToList();

            for (int i = 0; i < satirlar.Count; i++)
            {
                if (satirlar[i] == eskiSatir)
                {
                    satirlar[i] = yeniSatir;
                    break;
                }
            }

            File.WriteAllLines("Mekan.txt", satirlar);
            MessageBox.Show("Kayıt güncellendi.");

             // ListBox’ı yeniden doldur
        }
    }
}
