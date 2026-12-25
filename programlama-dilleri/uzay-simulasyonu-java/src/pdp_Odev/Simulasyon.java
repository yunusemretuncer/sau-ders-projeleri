package pdp_Odev;
import java.util.*;



public class Simulasyon {
	private List<Gezegen> gezegenList;
    private List<Uzay_Araci> aracList;
    private List<Kisi> kisiList;
    private int simulationHour = 0;
    
    public Simulasyon(List<Gezegen> gezegenList, List<Uzay_Araci> aracList, List<Kisi> kisiList) {
        this.gezegenList = gezegenList;
        this.aracList = aracList;
        this.kisiList = kisiList;
    }
    
    public boolean sameDay(Date date1, Date date2) {
        // Create calendar objects to compare the date components
        Calendar cal1 = Calendar.getInstance();
        Calendar cal2 = Calendar.getInstance();

        // Set the dates in the calendar objects
        cal1.setTime(date1);
        cal2.setTime(date2);

        // Compare year, month, and day
        return cal1.get(Calendar.YEAR) == cal2.get(Calendar.YEAR) &&
               cal1.get(Calendar.MONTH) == cal2.get(Calendar.MONTH) &&
               cal1.get(Calendar.DAY_OF_MONTH) == cal2.get(Calendar.DAY_OF_MONTH);
    }
    
    
    public void run() {
        while (true) {
            clearConsole();
            System.out.println("");
            System.out.println("");
            System.out.println("Simülasyon saati: " + simulationHour);
            
            // 1. Kisilerin ömrünü azalt
            for (Kisi kisi : kisiList) {
                kisi.setOmur(kisi.getOmur() - 1);

                if (kisi.getOmur() <= 0 && kisi.getArac() != null) {
                    Uzay_Araci arac = kisi.getArac();
                    if (!arac.getDurum().equals("imha") && !arac.getDurum().equals("vardı")) {
                        arac.setDurum("imha");
                        System.out.println("UYARI: " + kisi.getAd() + " öldü, bağlı olduğu araç (" + arac.getUzay_araci_adi() + ") imha edildi.");
                    }
                }
            }

            // 2. Gezegen saatlerini 1 saat ilerlet
            for (Gezegen g : gezegenList) {
                g.advanceOneHour(); // her gezegenin kendi saat dilimine göre işlem
            }

            // 3. Uzay araçlarını kontrol et
            for (Uzay_Araci arac : aracList) {
                if (arac.getDurum().equals("bekliyor")) {
                    if (sameDay(arac.getCikis_tarihi(), arac.getBaslangic().getGezegen_tarihi())) {
                        arac.setDurum("yolda");
                    }
                } else if (arac.getDurum().equals("yolda")) {
                    arac.setKalanSaat(arac.getKalanSaat() - 1);

                    if (arac.getKalanSaat() <= 0) {
                        arac.setDurum("vardı");
                        arac.setKalanSaat(0);
                        arac.getVaris().addToNufus(arac.getY_sayisi());
                    }
                }
            }

            // 4. Durumları yazdır
            ekraniYazdir(gezegenList, aracList, kisiList);

            // 5. Simülasyon bitiş kontrolü
            if (tumAraclarVardiMi()) {
                System.out.println("\nTüm araçlar varış yaptı veya imha oldu. Simülasyon tamamlandı.");
                break;
            }

            simulationHour++;
            try {
                Thread.sleep(500); // Görsel rahatlık için 0.5 saniye bekleme
            } catch (InterruptedException e) {
                e.printStackTrace();
            }
        }
    }
    private void clearConsole() {
        try {
            if (System.getProperty("os.name").contains("Windows"))
                new ProcessBuilder("cmd", "/c", "cls").inheritIO().start().waitFor();
            else
                System.out.print("\033[H\033[2J");
            System.out.flush();
        } catch (Exception ex) {
            System.out.println("Ekran temizlenemedi.");
        }
    }

    private boolean tumAraclarVardiMi() {
        for (Uzay_Araci arac : aracList) {
            if (!arac.getDurum().equals("vardı") && !arac.getDurum().equals("imha")) {
                return false;
            }
        }
        return true;
    }
    
    
	//sonra private yapa bilirim
	public static void ekraniYazdir(List<Gezegen> gezegenler, List<Uzay_Araci> araclar,List<Kisi> kisiList) 
	{
		System.out.print("Gezegenler:     ");
		for (Gezegen g : gezegenler) {
		    System.out.printf( "%-20s","--"+g.getGezegen_Adi()+"--");
		}
		System.out.println("");
		System.out.print("Tarih:         ");
		for (Gezegen g : gezegenler) {
		    System.out.printf( "%-20s",g.getGezegen_tarihi_as_string());
		}
		System.out.println("");
		System.out.print("Nufus:           ");
		for (Gezegen g : gezegenler) {
		    System.out.printf( "%-20d" ,g.getNufus());
		}
		System.out.println("");
		System.out.println("");
		System.out.println("Uzay Araclari:");
		System.out.printf("%-15s %-7s %-7s %-15s %-10s %-15s %-10s",
						"Arac Adi",
						"Cikis","Varis",
						"Varis Tarihi","Saat",
						"Cikis Tarihi","Durum");
		System.out.println("");
		System.out.println("");
		for (Uzay_Araci u : araclar) {
		    System.out.println(u);
		}
	}
}
