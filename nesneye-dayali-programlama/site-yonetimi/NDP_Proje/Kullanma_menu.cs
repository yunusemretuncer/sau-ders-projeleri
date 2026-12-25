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
    public partial class Kullanma_menu : Form
    {
        public Kullanma_menu()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private string? MekanBilgisiGetir(int id, string tur)
        {
            var satirlar = File.ReadAllLines("Mekan.txt");
            foreach (var satir in satirlar)
            {
                var parca = satir.Split(' ');
                if (parca.Length >= 3 &&
                    int.TryParse(parca[0], out int mekanId) &&
                    mekanId == id &&
                    parca[1].Equals(tur, StringComparison.OrdinalIgnoreCase))
                {
                    string mekanAd = parca[2];
                    return $"{mekanId} {tur} {mekanAd}";
                }
            }
            return null;
        }


        private bool? KisiBilgisiGetir(string tc)
        {
            var satirlar = File.ReadAllLines("Data.txt");
            foreach (var satir in satirlar)
            {
                var parca = satir.Split(' ');
                if (parca.Length >= 9 && parca[2] == tc)
                {
                    string borcDurumu = parca[8].Trim(); // Örn: "BorcuVarMi:Yok"

                    if (borcDurumu.EndsWith("Yok", StringComparison.OrdinalIgnoreCase))
                        return false;

                    if (borcDurumu.EndsWith("Var", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return null; // TC bulunamadıysa
        }



        private void Yazdır_Click(object sender, EventArgs e)
        {
            string tc = textBox1.Text.Trim();

            if (!int.TryParse(textBox2.Text.Trim(), out int mekanId))
            {
                MessageBox.Show("Geçerli bir Mekan ID giriniz.");
                return;
            }

            if (!checkBox1.Checked && !checkBox2.Checked)
            {
                MessageBox.Show("Lütfen Havuz veya Fitness seçiniz.");
                return;
            }

            string mekanTuru = checkBox1.Checked ? "Havuz" : "Fitness";
            string dosyaAdi = checkBox1.Checked ? "HavuzKul.txt" : "Fitness.txt";

            // Mekan kontrol
            string mekanBilgi = MekanBilgisiGetir(mekanId, mekanTuru);
            if (mekanBilgi == null)
            {
                MessageBox.Show($"Bu ID'ye ait bir {mekanTuru} bulunamadı.");
                return;
            }

            // TC'ye göre oturanı bul ve borç durumunu kontrol et
            bool? borcuVarMi = KisiBilgisiGetir(tc);
            if (borcuVarMi == null)
            {
                MessageBox.Show("Bu TC'ye ait oturan bulunamadı.");
                return;
            }

            string sonuc = borcuVarMi == true ? "Kullandırılmadı" : "Kullandırıldı";
            string satir = $"{tc} {mekanBilgi} {sonuc}";

            File.AppendAllText(dosyaAdi, satir + Environment.NewLine);

            MessageBox.Show($"İşlem tamamlandı: {sonuc}");

        }

        private void Kullanma_menu_Load(object sender, EventArgs e)
        {

        }
    }
}
