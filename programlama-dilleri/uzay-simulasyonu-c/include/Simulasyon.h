#ifndef SIMULASYON_H
#define SIMULASYON_H

#include "Kisi.h"
#include "Gezegen.h"
#include "UzayAraci.h"
#include "DosyaOku.h"


typedef struct SIMULASYON {
    Kisi* kisiList;
    int kisiSayisi;
    Gezegen* gezegenList;
    int gezegenSayisi;
    UzayAraci* aracList;
    int aracSayisi;
    int simulationHour;
} *Simulasyon;

Simulasyon new_Simulasyon(Gezegen* gezegenList, int gezegenSayisi,
                          UzayAraci* aracList, int aracSayisi,
                          Kisi* kisiList, int kisiSayisi);

void simulasyon_run(Simulasyon this);
void delete_Simulasyon(Simulasyon this);

#endif
