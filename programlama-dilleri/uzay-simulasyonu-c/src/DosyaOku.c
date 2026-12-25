#include "DosyaOku.h"

Gezegen gezegenMap[MAX_GEZEGEN];
int gezegenMapSize = 0;

UzayAraci aracMap[MAX_ARAC];
int aracMapSize = 0;

struct tm parse_date(const char* str) {
    struct tm tm = {0};
    sscanf(str, "%d-%d-%d", &tm.tm_year, &tm.tm_mon, &tm.tm_mday);
    tm.tm_year -= 1900;
    tm.tm_mon -= 1;
    return tm;
}

Gezegen find_gezegen_by_name(const char* name) {
    for (int i = 0; i < gezegenMapSize; i++) {
        if (strcmp(gezegen_get_ad(gezegenMap[i]), name) == 0) {
            return gezegenMap[i];
        }
    }
    return NULL;
}

UzayAraci find_arac_by_name(const char* name) {
    for (int i = 0; i < aracMapSize; i++) {
        if (strcmp(aracMap[i]->uzay_araci_adi, name) == 0) {
            return aracMap[i];
        }
    }
    return NULL;
}

Gezegen* dosya_oku_gezegenler(const char* dosyaAdi, int* gezegenSayisi) {
    FILE* f = fopen(dosyaAdi, "r");
    if (!f) {
        printf("Dosya açılamadı: %s\n", dosyaAdi);
        return NULL;
    }

    char line[256];
    *gezegenSayisi = 0;

    while (fgets(line, sizeof(line), f)) {
        

        // Satır sonlarındaki \n, \r karakterlerini temizlemek için gelişmiş strtok
        char* adi = strtok(line, "#\r\n");
        char* saat_str = strtok(NULL, "#\r\n");
        char* tarih_str = strtok(NULL, "#\r\n");

        if (!adi || !saat_str || !tarih_str) {
            printf(" -> HATALI veya eksik veri! Atlanıyor.\n");
            continue;
        }

        int saat = atoi(saat_str);
        struct tm tarih = parse_date(tarih_str);
        Gezegen g = new_Gezegen(adi, saat, tarih, 0);
        gezegenMap[gezegenMapSize++] = g;
    }

    fclose(f);
    *gezegenSayisi = gezegenMapSize;
    return gezegenMap;
}


UzayAraci* dosya_oku_araclar(const char* dosyaAdi, int* aracSayisi) {
    FILE* f = fopen(dosyaAdi, "r");
    if (!f) return NULL;

    char line[256];
    *aracSayisi = 0;

    while (fgets(line, sizeof(line), f)) {
        char* adi = strtok(line, "#");
        char* cikis_ad = strtok(NULL, "#");
        char* varis_ad = strtok(NULL, "#");
        char* tarih_str = strtok(NULL, "#");
        char* mesafe_str = strtok(NULL, "#");

        if (!adi || !cikis_ad || !varis_ad || !tarih_str || !mesafe_str) continue;

        struct tm cikis_tarih = parse_date(tarih_str);
        int mesafe = atoi(mesafe_str);

        Gezegen start = find_gezegen_by_name(cikis_ad);
        Gezegen dest = find_gezegen_by_name(varis_ad);
        if (!start || !dest) continue;

        time_t t = mktime(&cikis_tarih);
        float farkGun = difftime(t, mktime(&start->gezegen_tarihi)) / 86400.0;
        float localStartSaat = farkGun * start->gunun_kac_saat_oldugu;
        float toplamSaat = localStartSaat + mesafe;
        float destinationGun = toplamSaat / dest->gunun_kac_saat_oldugu;
        int eklenecekGun = (int)destinationGun;

        struct tm varis_tarih = dest->gezegen_tarihi;
        time_t vt = mktime(&varis_tarih);
        vt += eklenecekGun * 86400;
        varis_tarih = *localtime(&vt);

        UzayAraci u = new_UzayAraci(adi, start, dest, cikis_tarih, mesafe, 0, "bekliyor", varis_tarih);
        aracMap[aracMapSize++] = u;
    }

    fclose(f);
    *aracSayisi = aracMapSize;
    return aracMap;
}

Kisi* dosya_oku_kisiler(const char* dosyaAdi, int* kisiSayisi) {
    FILE* f = fopen(dosyaAdi, "r");
    if (!f) return NULL;

    static Kisi kisiler[100];
    *kisiSayisi = 0;

    char line[256];
    while (fgets(line, sizeof(line), f)) {
        char* adi = strtok(line, "#");
        char* yas_str = strtok(NULL, "#");
        char* omur_str = strtok(NULL, "#");
        char* arac_adi = strtok(NULL, "#");

        if (!adi || !yas_str || !omur_str || !arac_adi) continue;

        int yas = atoi(yas_str);
        int omur = atoi(omur_str);
        UzayAraci arac = find_arac_by_name(arac_adi);
        if (!arac) continue;

        Gezegen b_gezegen = arac->cikis_gezegeni;
        Kisi k = new_Kisi(adi, yas, arac, omur, b_gezegen);
        kisiler[(*kisiSayisi)++] = k;

        arac->yolcu_sayisi += 1;
        b_gezegen->nufus += 1;
    }

    fclose(f);
    kisiSayisi++;
    return kisiler;
}
