# Ders Projeleri

Sakarya Üniversitesi Bilgisayar Mühendisliği derslerinde yazdığım küçük projeler. Her klasör kendi başına derlenir.

| Proje | Dil | Ders | Konu |
|---|---|---|---|
| [DNA bağlı liste](veri-yapilari/dna-bagli-liste) | C++ | Veri Yapıları | İç içe çift yönlü bağlı liste, çaprazlama ve mutasyon |
| [İkili arama ağacı](veri-yapilari/ikili-arama-agaci) | C++ | Veri Yapıları | Ağaçları bağlı listede tutma, konsola çizme, aynalama |
| [Uzay simülasyonu (Java)](programlama-dilleri/uzay-simulasyonu-java) | Java | Programlama Dillerinin Prensipleri | Gezegen, araç ve yolcu sınıflarıyla saatlik simülasyon |
| [Uzay simülasyonu (C)](programlama-dilleri/uzay-simulasyonu-c) | C | Programlama Dillerinin Prensipleri | Aynı simülasyonun struct tabanlı C karşılığı |
| [Şehir simülasyonu (C)](programlama-dilleri/sehir-simulasyonu-c) | C | Programlama Dillerinin Prensipleri | Fonksiyon işaretçileriyle nesne yönelimli yapı, elle yazılmış JSON okuyucu |
| [Site yönetimi](nesneye-dayali-programlama/site-yonetimi) | C# | Nesneye Dayalı Programlama | Daire, sakin ve borç takibi yapan WinForms uygulaması |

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

**Şehir simülasyonu (C)**: Windows'ta `make`, Linux ve macOS'ta:

```bash
gcc -include unistd.h -Iinclude src/*.c -o sehir
./sehir
```

Örnek girdi: tur sayısı `2`, şehirler `25 37 48 62 14 90`, ardından satır ve sütun `1 2`.

**Site yönetimi**: Windows, .NET 8

```bash
dotnet run --project NDP_Proje
```

## Ayrı repolardaki projeler

- [CloudGuard AI](https://github.com/yunusemretuncer/cloudguard-ai): bulut güvenlik loglarını inceleyen yapay zeka ajanı
- [tarsau](https://github.com/yunusemretuncer/Sistem-Programlama-Projesi): C ile sıkıştırmasız arşivleyici
- [Şehir simülasyonu (Java)](https://github.com/yunusemretuncer/Java-Sehir-simulasyonu): yukarıdaki C sürümünün Java hâli
