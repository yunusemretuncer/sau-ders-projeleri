package pdp_Odev;

public class Kisi {
	
    private String isim;
    private int yas;
    private Uzay_Araci B_uzay_araci;
    private int omur;
    private Gezegen bulundugu_gezegen;

    //kurucu
    public Kisi(String isim, int yas, Uzay_Araci B_uzay_araci, int omur,Gezegen bulundugu_gezegen) {
        this.isim = isim;
        this.yas = yas;
        this.B_uzay_araci = B_uzay_araci;
        this.omur = omur;
        this.bulundugu_gezegen= bulundugu_gezegen;
    }
    public String getIsim() {
        return isim;
    }
    
    
    
    //
    public Uzay_Araci getArac() {
        return B_uzay_araci;
    }

    public int getOmur() {
        return omur;
    }

    public void setOmur(int omur) {
        this.omur = omur;
    }

    public String getAd() {
        return isim;
    }
}
