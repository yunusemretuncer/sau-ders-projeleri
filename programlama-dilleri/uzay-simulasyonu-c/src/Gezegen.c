#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "Gezegen.h"

Gezegen new_Gezegen(const char* adi, int saat, struct tm tarih, int nufus) {
    Gezegen this = (Gezegen)malloc(sizeof(struct GEZEGEN));
    if (!this) return NULL;

    this->gezegen_adi = strdup(adi);
    this->gunun_kac_saat_oldugu = saat;
    this->gezegen_tarihi = tarih;
    this->nufus = nufus;
    this->saat = 0.0f;

    return this;
}

void gezegen_gun_ilerle(Gezegen this) {
    time_t t = mktime(&this->gezegen_tarihi);
    t += 3600; // 1 saat
    this->gezegen_tarihi = *localtime(&t);
}

void gezegen_nufus_artir(Gezegen this, int kisi_sayisi) {
    this->nufus += kisi_sayisi;
}

void gezegen_advance_one_hour(Gezegen this) {
    this->saat += 1;

    printf("[Saat İlerlemesi] %s -> %.2f / %d saat\n", this->gezegen_adi, this->saat, this->gunun_kac_saat_oldugu);

    if (this->saat >= this->gunun_kac_saat_oldugu) {
        this->saat = 0;
        time_t t = mktime(&this->gezegen_tarihi);
        t += 86400; // 1 gün
        this->gezegen_tarihi = *localtime(&t);
        printf("[Tarih İlerledi] %s -> %s\n", this->gezegen_adi, gezegen_get_tarih_str(this));
    }
}


char* gezegen_get_tarih_str(Gezegen this) {
    static char buffer[11];
    strftime(buffer, sizeof(buffer), "%Y.%m.%d", &this->gezegen_tarihi);
    return buffer;
}

const char* gezegen_get_ad(Gezegen this) {
    return this->gezegen_adi;
}

int gezegen_get_nufus(Gezegen this) {
    return this->nufus;
}

int gezegen_get_saat(Gezegen this) {
    return this->gunun_kac_saat_oldugu;
}

struct tm gezegen_get_tarih(Gezegen this) {
    return this->gezegen_tarihi;
}

void delete_Gezegen(Gezegen this) {
    if (!this) return;
    free(this->gezegen_adi);
    free(this);
}
