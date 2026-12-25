#include <stdio.h>

#include "Simulasyon.h"
#include "DosyaOku.h"

int main() {
    int gezegenSayisi = 0;
    int aracSayisi = 0;
    int kisiSayisi = 0;

    // Dosyaları oku
    Gezegen* gezegenler = dosya_oku_gezegenler("Gezegenler.txt", &gezegenSayisi);
    UzayAraci* araclar = dosya_oku_araclar("Araclar.txt", &aracSayisi);
    Kisi* kisiler = dosya_oku_kisiler("Kisi.txt", &kisiSayisi);
    
    if (!gezegenler || !araclar || !kisiler) {
        printf("Dosya okuma sirasinda hata olustu.\n");
        return 1;
    }
    
    


    
    
    // Simülasyonu başlat
    Simulasyon sim = new_Simulasyon(gezegenler, gezegenSayisi, araclar, aracSayisi, kisiler, kisiSayisi);
    simulasyon_run(sim);
    delete_Simulasyon(sim);

    return 0;
}
