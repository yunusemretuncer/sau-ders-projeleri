#include <stdlib.h>
#include <string.h>
#include "Kisi.h"

Kisi new_Kisi(const char* isim, int yas, UzayAraci arac, int omur, Gezegen gezegen) {
    Kisi this = (Kisi)malloc(sizeof(struct KISI));
    if (!this) return NULL;

    this->isim = strdup(isim);
    this->yas = yas;
    this->b_uzay_araci = arac;
    this->omur = omur;
    this->bulundugu_gezegen = gezegen;

    return this;
}

const char* kisi_get_ad(Kisi this) {
    return this->isim;
}

int kisi_get_omur(Kisi this) {
    return this->omur;
}

void kisi_set_omur(Kisi this, int omur) {
    this->omur = omur;
}

UzayAraci kisi_get_arac(Kisi this) {
    return this->b_uzay_araci;
}

void delete_Kisi(Kisi this) {
    if (!this) return;
    free(this->isim);
    free(this);
}
