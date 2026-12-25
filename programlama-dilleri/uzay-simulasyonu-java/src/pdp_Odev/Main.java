package pdp_Odev;
import java.util.*;

public class Main {

	public static void clearScreen() {
        for (int i = 0; i < 50; i++) System.out.println();
    }
	
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		List<Gezegen> gezegenler = DosyaOku.gezegen_oku("Gezegenler.txt");
		List<Uzay_Araci> araclar= DosyaOku.arac_oku("Araclar.txt");
		List<Kisi> kisiler= DosyaOku.kisi_oku("Kisi.txt");
		
		Simulasyon sim = new Simulasyon(gezegenler,araclar,kisiler);
		
		sim.run();
        
		
		
		
		
		
	}

}
