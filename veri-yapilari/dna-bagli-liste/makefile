all: compile run

compile:
	g++ -I ./include/ -o ./lib/Dna.o -c ./src/Dna.cpp
	g++ -I ./include/ -o ./bin/Test ./lib/Dna.o ./src/Test.cpp

run:
	cls
	./bin/Test	
