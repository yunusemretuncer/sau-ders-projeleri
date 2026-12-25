all: compile run

compile:
	g++ -I ./include/ -o ./lib/TreesNode.o -c ./src/TreesNode.cpp
	g++ -I ./include/ -o ./lib/Ndraw.o -c ./src/Ndraw.cpp
	g++ -I ./include/ -o ./lib/Tdraw.o -c ./src/Tdraw.cpp
	g++ -I ./include/ -o ./bin/Test ./lib/TreesNode.o ./lib/Ndraw.o ./lib/Tdraw.o ./src/Main.cpp


run:
	cls
	./bin/Test	
