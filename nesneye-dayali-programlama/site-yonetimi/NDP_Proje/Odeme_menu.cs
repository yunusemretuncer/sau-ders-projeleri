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
    public partial class Odeme_menu : Form
    {
        public Odeme_menu()
        {
            InitializeComponent();
        }
        internal List<Daire> daireler = new List<Daire>();
        internal List<Oturan> oturanlar = new List<Oturan>();

        private void Odeme_menu_Load(object sender, EventArgs e)
        {
            daireler = new List<Daire>();
            oturanlar = new List<Oturan>();

            // Mekan.txt oku -> daireler listesi için (sadece "Daire" türündekiler)
            if (File.Exists("Mekan.txt"))
            {
                var mekanSatirlar = File.ReadAllLines("Mekan.txt");
                foreach (var satir in mekanSatirlar)
                {
                    var parca = satir.Split(' ');
                    // Format: Id Tür BinaNo DaireNo BorcuVarMi(Yok/Var)
                    if (parca.Length >= 5 && parca[1] == "Daire" &&
                        int.TryParse(parca[0], out int id) &&
                        int.TryParse(parca[2], out int binaNo) &&
                        int.TryParse(parca[3], out int daireNo))
                    {
                        bool borcuVarMi = parca[4].Equals("Var", StringComparison.OrdinalIgnoreCase);

                        daireler.Add(new Daire
                        {
                            Id = id,
                            Tur = parca[1],
                            BinaNo = binaNo,
                            DaireNo = daireNo,
                            BorcuVarMi = borcuVarMi
                        });
                    }
                }
            }

            // Data.txt oku -> oturanlar listesi için
            if (File.Exists("Data.txt"))
            {
                var dataSatirlar = File.ReadAllLines("Data.txt");
                foreach (var satir in dataSatirlar)
                {
                    var parca = satir.Split(' ');
                    // Format: Ad Soyad TC Reis(true/false) Id BinaNo DaireNo BorcuVarMi(Yok/Var)
                    if (parca.Length >= 9 &&
                        bool.TryParse(parca[4], out bool reis) &&
                        int.TryParse(parca[5], out int daireId) &&
                        int.TryParse(parca[6], out int binaNo) &&
                        int.TryParse(parca[7], out int daireNo))
                    {
                        bool borcuVarMi = parca[8].Equals("Var", StringComparison.OrdinalIgnoreCase);

                        oturanlar.Add(new SiteSakini
                        {
                            Ad = parca[0],
                            Soyad = parca[1],
                            TC = parca[2],
                            Reis = reis,
                            DaireId = daireId,
                            BorcuVarMi = borcuVarMi
                        });
                    }
                }
            }
            string dosyaYolu = "Mekan.txt";

            if (File.Exists(dosyaYolu))
            {
                var satirlar = File.ReadAllLines(dosyaYolu);
                foreach (var satir in satirlar)
                {
                    var parcalar = satir.Split(' ');

                    // Türü "Daire" olanları al
                    if (parcalar.Length >= 2 && parcalar[1] == "Daire")
                    {
                        listBox1.Items.Add(satir);
                    }
                }
            }
            else
            {
                MessageBox.Show("Mekan.txt dosyası bulunamadı.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int daireId))
            {
                MessageBox.Show("Geçerli bir Daire ID giriniz.");
                return;
            }

            // 1. Bellekteki Daire nesnesini bul ve güncelle
            Daire? hedefDaire = daireler.FirstOrDefault(d => d.Id == daireId);
            if (hedefDaire == null)
            {
                MessageBox.Show("Bu ID'ye sahip bir daire bulunamadı.");
                return;
            }

            hedefDaire.BorcuVarMi = false;

            // 2. Aynı ID'ye sahip oturanların borcunu kapat
            foreach (var kisi in oturanlar)
            {
                if (kisi.DaireId == daireId)
                {
                    kisi.BorcuVarMi = false;
                }
            }

            // 3. Mekan.txt'yi güncelle
            var mekanSatirlar = File.ReadAllLines("Mekan.txt");
            for (int i = 0; i < mekanSatirlar.Length; i++)
            {
                var parca = mekanSatirlar[i].Split(' ');
                if (parca.Length >= 5 &&
                    int.TryParse(parca[0], out int id) &&
                    parca[1] == "Daire" &&
                    id == daireId)
                {
                    parca[4] = "Yok";
                    mekanSatirlar[i] = string.Join(" ", parca);
                    break;
                }
            }
            File.WriteAllLines("Mekan.txt", mekanSatirlar);

            // 4. Data.txt'yi güncelle
            var dataSatirlar = File.ReadAllLines("Data.txt");
            for (int i = 0; i < dataSatirlar.Length; i++)
            {
                var parca = dataSatirlar[i].Split(' ');
                if (parca.Length >= 9 &&
                    int.TryParse(parca[5], out int id) &&
                    id == daireId)
                {
                    parca[8] = "Yok"; // BorcuVarMi:Yok formatı dosyada farklı olabilir, düzenle
                    dataSatirlar[i] = string.Join(" ", parca);
                }
            }

            string satir = $"{daireId}";

            File.WriteAllLines("Data.txt", dataSatirlar);
            File.AppendAllText("Odeme.txt", satir + "Daire İD'li dairenin borcu ödendi" + Environment.NewLine);

            MessageBox.Show("Ödeme işlemi başarıyla tamamlandı. Borçlar güncellendi.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text.Trim(), out int daireId))
            {
                MessageBox.Show("Geçerli bir Daire ID giriniz.");
                return;
            }

            // 1. Bellekteki Daire nesnesini bul ve güncelle
            Daire? hedefDaire = daireler.FirstOrDefault(d => d.Id == daireId);
            if (hedefDaire == null)
            {
                MessageBox.Show("Bu ID'ye sahip bir daire bulunamadı.");
                return;
            }

            hedefDaire.BorcuVarMi = true;

            // 2. Aynı ID'ye sahip oturanların borcunu kapat
            foreach (var kisi in oturanlar)
            {
                if (kisi.DaireId == daireId)
                {
                    kisi.BorcuVarMi = true;
                }
            }

            // 3. Mekan.txt'yi güncelle
            var mekanSatirlar = File.ReadAllLines("Mekan.txt");
            for (int i = 0; i < mekanSatirlar.Length; i++)
            {
                var parca = mekanSatirlar[i].Split(' ');
                if (parca.Length >= 5 &&
                    int.TryParse(parca[0], out int id) &&
                    parca[1] == "Daire" &&
                    id == daireId)
                {
                    parca[4] = "var";
                    mekanSatirlar[i] = string.Join(" ", parca);
                    break;
                }
            }
            File.WriteAllLines("Mekan.txt", mekanSatirlar);

            // 4. Data.txt'yi güncelle
            var dataSatirlar = File.ReadAllLines("Data.txt");
            for (int i = 0; i < dataSatirlar.Length; i++)
            {
                var parca = dataSatirlar[i].Split(' ');
                if (parca.Length >= 9 &&
                    int.TryParse(parca[5], out int id) &&
                    id == daireId)
                {
                    parca[8] = "var";
                    dataSatirlar[i] = string.Join(" ", parca);
                }
            }

            string satir = $"{daireId}";

            File.WriteAllLines("Data.txt", dataSatirlar);
            File.AppendAllText("Odeme.txt", satir + "Daire İD'li daireye borc eklendi" + Environment.NewLine);

            MessageBox.Show("Borc atama işlemi başarıyla tamamlandı. Borçlar güncellendi.");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string dosyaYolu = "Mekan.txt";
            if (File.Exists(dosyaYolu))
            {
                var satirlar = File.ReadAllLines(dosyaYolu);
                foreach (var satir in satirlar)
                {
                    var parcalar = satir.Split(' ');

                    // Türü "Daire" olanları al
                    if (parcalar.Length >= 2 && parcalar[1] == "Daire")
                    {
                        listBox1.Items.Add(satir);
                    }
                }
            }
            else
            {
                MessageBox.Show("Mekan.txt dosyası bulunamadı.");
            }



            listBox2.Items.Clear(); // Önceki verileri temizle

            string dosyaAdi = "Odeme.txt";

            if (File.Exists(dosyaAdi))
            {
                string[] satirlar = File.ReadAllLines(dosyaAdi);
                foreach (string satir in satirlar)
                {
                    listBox2.Items.Add(satir);
                }
            }
            else
            {
                MessageBox.Show("Odeme.txt dosyası bulunamadı.");
            }
        }
    }
}
