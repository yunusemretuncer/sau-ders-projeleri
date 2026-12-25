#include <iostream>
#include <fstream>
#include <sstream>
#include <string>

using namespace std;

// Node for each gene
struct GeneNode {
    char gene;
    GeneNode* next;
    GeneNode* prev;

    GeneNode(char g);
};

// Node for each chromosome
struct ChromosomeNode {
    GeneNode* genesHead;
    GeneNode* genesTail;
    ChromosomeNode* next;
    ChromosomeNode* prev;

    ChromosomeNode();

    // Add a gene to this chromosome's linked list of genes
    void addGene(char gene);
    

    // Print genes of this chromosome
    void printGenes()const;
};

// DNA structure containing a list of chromosomes
class DNA {
private:
    ChromosomeNode* chromosomesHead;

public:
    DNA();
    // Add a chromosome to the linked list of chromosomes
    void addChromosome(const string& genes);

    // Print the entire DNA structure
    void printDNA()const;

    // Load DNA structure from a file
    void loadFromFile(const string& filename);

    void change(const string& filename, int chromosomeIndex, int geneIndex);

    void combineChromosomes(const string& filename, int chromosomeIndex1, int chromosomeIndex2);

    void printOn();

    
};

void processOperations(const string& operationsFile, DNA& dna, const string& outputFile);

