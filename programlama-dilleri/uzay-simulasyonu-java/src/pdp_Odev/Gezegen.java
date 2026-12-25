package pdp_Odev;
import java.util.Calendar;
import java.util.Date;
import java.text.SimpleDateFormat;

public class Gezegen {
	private String Gezegen_Adi;
    private int Gunun_kac_saat_oldugu;
    private Date Gezegen_tarihi;
    private int Nufus;

    // kurucu
    public Gezegen(String Gezegen_Adi, int Gunun_kac_saat_oldugu, Date Gezegen_tarihi, int Nufus) {
        this.Gezegen_Adi = Gezegen_Adi;
        this.Gunun_kac_saat_oldugu = Gunun_kac_saat_oldugu;
        this.Gezegen_tarihi = Gezegen_tarihi;
        this.Nufus = Nufus;
    }
    public int getGunun_kac_saat_oldugu() {
        return Gunun_kac_saat_oldugu;
    }
    
    public String getGezegen_Adi() {
        return Gezegen_Adi;
    }
    public int getNufus() {
        return Nufus;
    }
    public Date getGezegen_tarihi() {
        
        return Gezegen_tarihi;  
    }
    public String getGezegen_tarihi_as_string() {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy.MM.dd");  // Define the format
        return sdf.format(Gezegen_tarihi);  // Format the date and return as String
    }
    
    
    public void gunIlerle() {
        Calendar cal = Calendar.getInstance();
        cal.setTime(this.Gezegen_tarihi);
        cal.add(Calendar.HOUR_OF_DAY, 1);
        this.Gezegen_tarihi = cal.getTime();
    }

    public void nufusArtir(int yolcuSayisi) {
        this.Nufus += yolcuSayisi;
    }
    
    @Override
    public String toString() {
        return String.format("%-15s\n"+" %-15s\n"+" %-15s\n", Gezegen_Adi,getGezegen_tarihi(),Nufus );
    }
    
    
    private float saat = 0;

    public void advanceOneHour() {
        saat += 1;
        if (saat >= Gunun_kac_saat_oldugu) {
            saat = 0;
            Calendar cal = Calendar.getInstance();
            cal.setTime(this.Gezegen_tarihi);
            cal.add(Calendar.DATE, 1);
            this.Gezegen_tarihi = cal.getTime();
        }
    }
    public void addToNufus(int kisiSayisi) {
        this.Nufus += kisiSayisi;
    }
}
