# Ders Projeleri

Sakarya Üniversitesi Bilgisayar Mühendisliği derslerinde yazdığım küçük projeler. Her klasör kendi başına derlenir.

| Proje | Dil | Ders | Konu |
|---|---|---|---|
| DNA bağlı liste | C++ | Veri Yapıları | İç içe çift yönlü bağlı liste, çaprazlama ve mutasyon |
| İkili arama ağacı | C++ | Veri Yapıları | Ağaçları bağlı listede tutma, konsola çizme, aynalama |
| Uzay simülasyonu (Java) | Java | Programlama Dillerinin Prensipleri | Gezegen, araç ve yolcu sınıflarıyla saatlik simülasyon |
| Uzay simülasyonu (C) | C | Programlama Dillerinin Prensipleri | Aynı simülasyonun struct tabanlı C karşılığı |
| Site yönetimi | C# | Nesneye Dayalı Programlama | Daire, sakin ve borç takibi yapan WinForms uygulaması |
| Kelime quiz | C# | Nesneye Dayalı Programlama | Sözlük dosyasından dört seçenekli, puanlı İngilizce kelime testi |

## Çalıştırma

Komutlar ilgili proje klasöründe çalıştırılır.

**DNA bağlı liste, ikili arama ağacı**

```bash
make compile
./bin/Test
```

Ağaç programında `a` / `d` gezinir, `w` aynalar, `s` siler, `x` çıkar.

**Uzay simülasyonu (Java)**

```bash
javac -encoding UTF-8 -d out src/pdp_Odev/*.java
java -cp out pdp_Odev.Main
```

**Uzay simülasyonu (C)**: Windows, MinGW

```bash
make derleme
./bin/program
```

**Site yönetimi**: Windows, .NET 8

```bash
dotnet run --project NDP_Proje
```

**Kelime quiz**: Windows, .NET 8

```bash
dotnet run --project ndp_2
```
