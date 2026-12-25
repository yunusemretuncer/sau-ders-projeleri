#ifndef UZAYARACI_H
#define UZAYARACI_H

#include <time.h>
#include "Gezegen.h"

typedef struct UZAY_ARACI {
    char* uzay_araci_adi;
    Gezegen cikis_gezegeni;
    Gezegen varis_gezegeni;
    struct tm cikis_tarihi;
    struct tm varis_tarihi;
    int mesafe_saat_olarak;
    int yolcu_sayisi;
    char* durum;
} *UzayAraci;

UzayAraci new_UzayAraci(const char* adi, Gezegen cikis, Gezegen varis, struct tm cikis_tarih,
                        int mesafe, int yolcu, const char* durum, struct tm varis_tarih);
void uzay_araci_set_durum(UzayAraci this, const char* durum);
const char* uzay_araci_get_durum(UzayAraci this);
void uzay_araci_set_kalan_saat(UzayAraci this, int saat);
int uzay_araci_get_kalan_saat(UzayAraci this);
void delete_UzayAraci(UzayAraci this);

#endif
