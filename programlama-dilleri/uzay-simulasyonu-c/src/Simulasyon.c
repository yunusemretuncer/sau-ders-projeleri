#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <windows.h>
#include "Simulasyon.h"

Simulasyon new_Simulasyon(Gezegen* gezegenList, int gezegenSayisi,
                          UzayAraci* aracList, int aracSayisi,
                          Kisi* kisiList, int kisiSayisi) {
    Simulasyon this = (Simulasyon)malloc(sizeof(struct SIMULASYON));
    this->gezegenList = gezegenList;
    this->gezegenSayisi = gezegenSayisi;
    this->aracList = aracList;
    this->aracSayisi = aracSayisi;
    this->kisiList = kisiList;
    this->kisiSayisi = kisiSayisi;
    this->simulationHour = 0;
    return this;
}

int same_day(struct tm a, struct tm b) {
    return a.tm_year == b.tm_year &&
           a.tm_mon == b.tm_mon &&
           a.tm_mday == b.tm_mday;
}

void simulasyon_run(Simulasyon this) {
    while (1) {
        printf("\nSimulasyon Saati: %d\n", this->simulationHour);

        // 1. Kişilerin ömrünü azalt
        for (int i = 0; i < this->kisiSayisi; i++) {
            Kisi k = this->kisiList[i];
            int yeniOmur = kisi_get_omur(k) - 1;
            kisi_set_omur(k, yeniOmur);

            if (yeniOmur <= 0 && kisi_get_arac(k)) {
                UzayAraci arac = kisi_get_arac(k);
                if (strcmp(uzay_araci_get_durum(arac), "imha") != 0 &&
                    strcmp(uzay_araci_get_durum(arac), "vardi") != 0) { // düzeltildi
                    uzay_araci_set_durum(arac, "imha");
                    printf("UYARI: %s oldu, araci (%s) imha edildi.\n",
                           kisi_get_ad(k), arac->uzay_araci_adi);
                }
            }
        }

        // 2. Gezegen saatini ilerlet
        for (int i = 0; i < this->gezegenSayisi; i++) {
            gezegen_advance_one_hour(this->gezegenList[i]);
        }

        // 3. Uzay araçlarını kontrol et
        for (int i = 0; i < this->aracSayisi; i++) {
            UzayAraci a = this->aracList[i];

            if (strcmp(a->durum, "bekliyor") == 0) {
                if (same_day(a->cikis_tarihi, a->cikis_gezegeni->gezegen_tarihi)) {
                    uzay_araci_set_durum(a, "yolda");
                }
            } else if (strcmp(a->durum, "yolda") == 0) {
                uzay_araci_set_kalan_saat(a, uzay_araci_get_kalan_saat(a) - 1);

                if (uzay_araci_get_kalan_saat(a) <= 0) {
                    uzay_araci_set_durum(a, "vardi"); // düzeltildi
                    uzay_araci_set_kalan_saat(a, 0);
                    gezegen_nufus_artir(a->varis_gezegeni, a->yolcu_sayisi);
                }
            }
        }

        // 4. Durumları yazdır
        printf("\nGezegenler:\n");
        for (int i = 0; i < this->gezegenSayisi; i++) {
            Gezegen g = this->gezegenList[i];
            printf("%s | Tarih: %s | Nüfus: %d\n",
                   gezegen_get_ad(g),
                   gezegen_get_tarih_str(g),
                   gezegen_get_nufus(g));
        }

        printf("\nUzay Araclari:\n");
        for (int i = 0; i < this->aracSayisi; i++) {
            UzayAraci a = this->aracList[i];
            printf("%s | %s -> %s | Durum: %s | Kalan Saat: %d\n",
                   a->uzay_araci_adi,
                   gezegen_get_ad(a->cikis_gezegeni),
                   gezegen_get_ad(a->varis_gezegeni),
                   a->durum,
                   a->mesafe_saat_olarak);
        }

        // 5. Bitiş kontrolü
        int bitti = 1;
        for (int i = 0; i < this->aracSayisi; i++) {
            const char* d = uzay_araci_get_durum(this->aracList[i]);
            if (strcmp(d, "vardi") != 0 && strcmp(d, "imha") != 0) {
                bitti = 0;
                break;
            }
        }

        if (bitti) {
            printf("\nTum araçlar varis yapti veya imha oldu. Simulasyon tamamlandi.\n");
            break;
        }

        this->simulationHour++;
        Sleep(500); // düzeltildi
    }
}

void delete_Simulasyon(Simulasyon this) {
    free(this);
}
