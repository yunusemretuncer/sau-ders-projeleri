#ifndef DOSYAOKU_H
#define DOSYAOKU_H

#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>
#include "Kisi.h"
#include "UzayAraci.h"
#include "Gezegen.h"

#define MAX_GEZEGEN 100
#define MAX_ARAC 100

// Kayıtlı gezegen ve araçları hafızada tutmak için
extern Gezegen gezegenMap[MAX_GEZEGEN];
extern int gezegenMapSize;

extern UzayAraci aracMap[MAX_ARAC];
extern int aracMapSize;

Gezegen find_gezegen_by_name(const char* name);
UzayAraci find_arac_by_name(const char* name);

Kisi* dosya_oku_kisiler(const char* dosyaAdi, int* kisiSayisi);
Gezegen* dosya_oku_gezegenler(const char* dosyaAdi, int* gezegenSayisi);
UzayAraci* dosya_oku_araclar(const char* dosyaAdi, int* aracSayisi);

#endif
