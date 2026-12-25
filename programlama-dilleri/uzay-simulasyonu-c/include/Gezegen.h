#ifndef GEZEGEN_H
#define GEZEGEN_H

#include <time.h>

typedef struct GEZEGEN {
    char* gezegen_adi;
    int gunun_kac_saat_oldugu;
    struct tm gezegen_tarihi;
    int nufus;
    float saat;
} *Gezegen;

Gezegen new_Gezegen(const char* adi, int saat, struct tm tarih, int nufus);

void gezegen_gun_ilerle(Gezegen this);
void gezegen_nufus_artir(Gezegen this, int kisi_sayisi);
void gezegen_advance_one_hour(Gezegen this);
char* gezegen_get_tarih_str(Gezegen this);
const char* gezegen_get_ad(Gezegen this);
int gezegen_get_nufus(Gezegen this);
int gezegen_get_saat(Gezegen this);
struct tm gezegen_get_tarih(Gezegen this);

void delete_Gezegen(Gezegen this);

#endif
