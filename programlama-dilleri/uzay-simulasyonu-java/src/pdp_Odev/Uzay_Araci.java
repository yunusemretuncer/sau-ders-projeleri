package pdp_Odev;
import java.util.Date;
import java.text.ParseException;
import java.text.SimpleDateFormat;

public class Uzay_Araci {
	private String Uzay_araci_adi;
    public Gezegen cikis_gezegeni;
    private Gezegen varis_gezegeni;
    private Date cikis_tarihi;
    private int mesafe_saat_olarak;
    private int yolcu_sayisi;
    private String durum = "Bekliyor";
    private Date varis_tarihi;

    public Uzay_Araci(String Uzay_araci_adi, Gezegen cikis_gezegeni, Gezegen varis_gezegeni,
    		Date cikis_tarihi, int mesafe_saat_olarak,int yolcu_sayisiprivate, String durum, Date varis_tarihi) {
        this.Uzay_araci_adi = Uzay_araci_adi;
        this.cikis_gezegeni = cikis_gezegeni;
        this.varis_gezegeni = varis_gezegeni;
        this.cikis_tarihi = cikis_tarihi;
        this.mesafe_saat_olarak = mesafe_saat_olarak;
        this.yolcu_sayisi = yolcu_sayisi;
        this.durum = durum;
        this.varis_tarihi = varis_tarihi;
        
    }
    
    public String getCikisTarihi() {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy.MM.dd");
        return sdf.format(cikis_tarihi);
        
    }
    public String getVarisTarihi() {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy.MM.dd");
        return sdf.format(varis_tarihi);
        
    }
    public Gezegen getcikis_gezegeni() {
        return cikis_gezegeni;
    }
    public String getUzay_araci_adi() {
        return Uzay_araci_adi;
    }
    public int getY_sayisi() {
        return yolcu_sayisi;
    }

    public void setY_sayisi(int y_sayisi) {
        this.yolcu_sayisi = y_sayisi;
    }

    public void setVarisTarihi(String tarih) {
    	try {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy.MM.dd");
            this.varis_tarihi = sdf.parse(tarih);
        } catch (ParseException e) {
            e.printStackTrace(); // veya log atabilirsin
        }
    }
    

    public int getYolcu_sayisi() {
        return this.yolcu_sayisi;
    }
    @Override
    public String toString() {
        return String.format("%-15s %-7s %-7s %-15s %-10d %-15s %-10s %-10d",
                             Uzay_araci_adi,
                             cikis_gezegeni.getGezegen_Adi(),
                             varis_gezegeni.getGezegen_Adi(),
                             getCikisTarihi(),
                             mesafe_saat_olarak,
        					 getVarisTarihi(),durum,
        					 getY_sayisi());
    }
    
    
    public String getDurum() {
        return durum;
    }

    public void setDurum(String durum) {
        this.durum = durum;
    }

    public int getKalanSaat() {
        return mesafe_saat_olarak;
    }

    public void setKalanSaat(int kalanSaat) {
        this.mesafe_saat_olarak = kalanSaat;
    }

    public Gezegen getBaslangic() {
        return cikis_gezegeni;
    }

    public Gezegen getVaris() {
        return varis_gezegeni;
    }

    

    public Date getCikis_tarihi() {
        return cikis_tarihi;
    }

    public Date getVaris_tarihi() {
        return varis_tarihi;
    }
    
}
