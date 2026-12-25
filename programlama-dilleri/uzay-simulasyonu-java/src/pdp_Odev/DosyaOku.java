package pdp_Odev;
import java.io.*;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.*;



public class DosyaOku {
	static Map<String, Gezegen> gezegenMap = new HashMap<>();
	static Map<String, Uzay_Araci> aracMap = new HashMap<>();
	//gezegenleri oku ve olustur 
	public static List<Gezegen> gezegen_oku(String dosyaAdi) {
        List<Gezegen> gezegenList = new ArrayList<>();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");
        
        
        
        
        try (BufferedReader reader = new BufferedReader(new FileReader(dosyaAdi))) {
            String line;
            while ((line = reader.readLine()) != null) {
                String[] parts = line.split("#");
                if (parts.length != 3) continue;

                String adi = parts[0].trim();
                int saat = Integer.parseInt(parts[1]);
                Date tarih = sdf.parse(parts[2]);
                int nufus = 0;
                
                

                Gezegen g = new Gezegen(adi, saat, tarih,nufus);
                
                
                gezegenList.add(g);
                gezegenMap.put(adi, g);
            }

        } catch (IOException | ParseException e) {
            System.out.println("Hata: " + e.getMessage());
        }

        return gezegenList;
    }
	
	//aracları oku ve olustur 
	public static List<Uzay_Araci> arac_oku(String dosyaAdi) {
        List<Uzay_Araci> aracList = new ArrayList<>();
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");

        try (BufferedReader reader = new BufferedReader(new FileReader(dosyaAdi))) {
            String line;
            while ((line = reader.readLine()) != null) {
                String[] parts = line.split("#");
                if (parts.length != 5) continue;

                String adi = parts[0];
                String cikis = parts[1].trim();
                String varis  = parts[2].trim();
                
                Gezegen start = gezegenMap.get(cikis);
                Gezegen destination = gezegenMap.get(varis);
                Date c_tarih = sdf.parse(parts[3]);
                int mesafe = Integer.parseInt(parts[4]);
                
                int y_sayisi = 0;
                String durum  = "bekliyor";
                
                long farkGun = (c_tarih.getTime() - start.getGezegen_tarihi().getTime()) / (1000 * 60 * 60 * 24); // Earth days
                float localStartSaat = farkGun * start.getGunun_kac_saat_oldugu();
                float toplamSaat = localStartSaat + mesafe;
                float destinationGun = toplamSaat / destination.getGunun_kac_saat_oldugu();
                int eklenecekGun = (int) destinationGun;

                Calendar cal = Calendar.getInstance();
                cal.setTime(destination.getGezegen_tarihi());
                cal.add(Calendar.DATE, eklenecekGun);
                Date v_tarih = cal.getTime();

                Uzay_Araci u = new Uzay_Araci(adi,start, destination, c_tarih,mesafe,y_sayisi,durum,v_tarih);
                aracList.add(u);
                aracMap.put(adi, u);
            }

        } catch (IOException | ParseException e) {
            System.out.println("Hata: " + e.getMessage());
        }
       
        return aracList;
    }
	
	public static List<Kisi> kisi_oku(String dosyaAdi) {
        List<Kisi> kisiList = new ArrayList<>();
        

        try (BufferedReader reader = new BufferedReader(new FileReader(dosyaAdi))) {
            String line;
            while ((line = reader.readLine()) != null) {
                String[] parts = line.split("#");
                
                if (parts.length != 4) continue;

                String adi = parts[0];
                int yas = Integer.parseInt(parts[1]);
                
                String key =parts[3];
                Uzay_Araci arac = aracMap.get(key);
                
                int omur = Integer.parseInt(parts[2]);
                Gezegen b_gezegen =arac.getcikis_gezegeni();
                Kisi k = new Kisi(adi,yas,arac,omur,b_gezegen);
                kisiList.add(k);
                
                if (arac != null) {
                    arac.setY_sayisi(arac.getY_sayisi() + 1);
                } 
                if(b_gezegen!=null) {
                	b_gezegen.nufusArtir(1);
                }
            }

        } catch (IOException e) {
            System.out.println("Hata: " + e.getMessage());
        }
       
        return kisiList;
    }
}
