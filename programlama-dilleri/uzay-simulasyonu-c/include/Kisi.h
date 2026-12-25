#ifndef KISI_H
#define KISI_H

#include "UzayAraci.h"
#include "Gezegen.h"

typedef struct KISI {
    char* isim;
    int yas;
    UzayAraci b_uzay_araci;
    int omur;
    Gezegen bulundugu_gezegen;
} *Kisi;

// Constructor benzeri
Kisi new_Kisi(const char* isim, int yas, UzayAraci arac, int omur, Gezegen gezegen);

// Getter'lar
const char* kisi_get_ad(Kisi this);
int kisi_get_omur(Kisi this);
void kisi_set_omur(Kisi this, int omur);
UzayAraci kisi_get_arac(Kisi this);

void delete_Kisi(Kisi this); // bellek temizliği

#endif
