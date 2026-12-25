Tum: derleme calistirma

derleme:
	gcc -I ./include/ -o ./lib/Gezegen.o -c ./src/Gezegen.c
	gcc -I ./include/ -o ./lib/Kisi.o -c ./src/Kisi.c
	gcc -I ./include/ -o ./lib/UzayAraci.o -c ./src/UzayAraci.c
	gcc -I ./include/ -o ./lib/DosyaOku.o -c ./src/DosyaOku.c
	gcc -I ./include/ -o ./lib/Simulasyon.o -c ./src/Simulasyon.c
	gcc -I ./include/ -o ./bin/program ./lib/Gezegen.o ./lib/Kisi.o ./lib/UzayAraci.o ./lib/DosyaOku.o ./lib/Simulasyon.o ./src/Main.c

calistirma:
	./bin/program

temiz:
	rm -rf ./lib/*.o ./bin/program



