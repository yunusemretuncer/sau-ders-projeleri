#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "UzayAraci.h"

UzayAraci new_UzayAraci(const char* adi, Gezegen cikis, Gezegen varis, struct tm cikis_tarih,
                        int mesafe, int yolcu, const char* durum, struct tm varis_tarih) {
    UzayAraci this = (UzayAraci)malloc(sizeof(struct UZAY_ARACI));
    if (!this) return NULL;

    this->uzay_araci_adi = strdup(adi);
    this->cikis_gezegeni = cikis;
    this->varis_gezegeni = varis;
    this->cikis_tarihi = cikis_tarih;
    this->varis_tarihi = varis_tarih;
    this->mesafe_saat_olarak = mesafe;
    this->yolcu_sayisi = yolcu;
    this->durum = strdup(durum);

    return this;
}

void uzay_araci_set_durum(UzayAraci this, const char* durum) {
    free(this->durum);
    this->durum = strdup(durum);
}

const char* uzay_araci_get_durum(UzayAraci this) {
    return this->durum;
}

void uzay_araci_set_kalan_saat(UzayAraci this, int saat) {
    this->mesafe_saat_olarak = saat;
}

int uzay_araci_get_kalan_saat(UzayAraci this) {
    return this->mesafe_saat_olarak;
}

void delete_UzayAraci(UzayAraci this) {
    if (!this) return;
    free(this->uzay_araci_adi);
    free(this->durum);
    free(this);
}
