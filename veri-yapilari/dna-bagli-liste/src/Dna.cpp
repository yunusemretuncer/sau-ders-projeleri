/**       
* @ Dna.cpp 
* @ dna.txt üstünde farklı farklı işlemler
* @ 2. Ögretim C grubu  
* @ 1. ödev
* @ 09.11.2024 
* @ Yunus Emre Tuncer
*/ 



#include <iostream>
#include <fstream>
#include <sstream>
#include <string>
#include "Dna.hpp"

using namespace std;

// Node for each gene

GeneNode::GeneNode(char g) : gene(g), next(nullptr), prev(nullptr) {}





ChromosomeNode::ChromosomeNode() : genesHead(nullptr), genesTail(nullptr), next(nullptr), prev(nullptr) {}

    // Bu kromozomun bağlantılı gen listesine bir gen ekleyin
    void ChromosomeNode::addGene(char gene) {
    GeneNode* newGene = new GeneNode(gene);

    if (!genesHead) {
        // Liste boşsa, yeni gen hem baş hem de kuyruktur
        genesHead = newGene;
        genesTail = newGene;
    } else {
        // Yeni geni eklemek için doğrudan genesTail'i kullanın
        genesTail->next = newGene;
        newGene->prev = genesTail;
        genesTail = newGene; 
    }
}

    // Bu kromozomun genlerini yazdır
    void ChromosomeNode::printGenes() const {
        GeneNode* current = genesHead;
        while (current) {
            cout << current->gene << " ";
            current = current->next;
        }
    }


// Kromozomların listesini içeren DNA yapısı

    DNA::DNA() : chromosomesHead(nullptr) {}

    // Bağlantılı kromozom listesine bir kromozom ekleyin
    void DNA:: addChromosome(const string& genes) {
        ChromosomeNode* newChromosome = new ChromosomeNode();
        for (char gene : genes) {
            if (gene != ' ') {  // boşlukları atlamak için
                newChromosome->addGene(gene);
            }
        }

        if (!chromosomesHead) {
            chromosomesHead = newChromosome;
        }
        else {
            ChromosomeNode* tail = chromosomesHead;
            while (tail->next) {
                tail = tail->next;
            }
            tail->next = newChromosome;
            newChromosome->prev = tail;
        }
    }

    // DNA yapısının tamamını yazdır bu suan aktif kullanılmıyor ama kodu yazarken calışıp calışmadıgını gösteriyordu
    void DNA:: printDNA() const {
        ChromosomeNode* current = chromosomesHead;
        while (current) {
            current->printGenes();
            std::cout << std::endl;
            current = current->next;
        }
    }

    // Load DNA structure from a file
    void DNA::loadFromFile(const string& filename) {
        ifstream file(filename);
        if (!file) {
            cerr << "Error: Could not open file " << filename << std::endl;
            return;
        }

        string line;
        while (getline(file, line)) {
            addChromosome(line);
        }
    }

    void DNA::change(const string& filename, int chromosomeIndex, int geneIndex) {
    // Seçilen kromozoma gidin
    ChromosomeNode* currentChromosome = chromosomesHead;
    int currentChromosomeIndex = 1;
    while (currentChromosome && currentChromosomeIndex < chromosomeIndex) {
        currentChromosome = currentChromosome->next;
        currentChromosomeIndex++;
    }

    // Kromozomun var olup olmadığını kontrol edin
    if (!currentChromosome) {
        std::cerr << "Error: Chromosome " << chromosomeIndex << " does not exist." << std::endl;
        return;
    }

    // Kromozom içindeki seçilen gen'e gidin
    GeneNode* currentGene = currentChromosome->genesHead;
    int currentGeneIndex = 1;
    while (currentGene && currentGeneIndex < geneIndex) {
        currentGene = currentGene->next;
        currentGeneIndex++;
    }

    // Genin var olup olmadığını kontrol edin
    if (!currentGene) {
        std::cerr << "Error: Gene " << geneIndex << " does not exist in chromosome " << chromosomeIndex << "." << std::endl;
        return;
    }

    // geni değiştir
    currentGene->gene = 'X';

    // Değişikliği dosyaya yazın
    ofstream outFile(filename);
    if (!outFile) {
        cerr << "Error: Could not open file " << filename << " for writing." << std::endl;
        return;
    }

    ChromosomeNode* tempChromosome = chromosomesHead;
    while (tempChromosome) {
        GeneNode* tempGene = tempChromosome->genesHead;
        while (tempGene) {
            outFile << tempGene->gene;
            if (tempGene->next) {
                outFile << " ";
            }
            tempGene = tempGene->next;
        }
        outFile << endl;
        tempChromosome = tempChromosome->next;
    }
    outFile.close();
}


void DNA::combineChromosomes(const string& filename, int chromosomeIndex1, int chromosomeIndex2) {
    // Kromozom 1'i bulun
    ChromosomeNode* chromosome1 = chromosomesHead;
    int currentIndex = 1;
    while (chromosome1 && currentIndex < chromosomeIndex1) {
        chromosome1 = chromosome1->next;
        currentIndex++;
    }

    if (!chromosome1) {
        std::cerr << "Error: Chromosome " << chromosomeIndex1 << " does not exist." << std::endl;
        return;
    }

    // Kromozom 2'i bulun
    ChromosomeNode* chromosome2 = chromosomesHead;
    currentIndex = 1;
    while (chromosome2 && currentIndex < chromosomeIndex2) {
        chromosome2 = chromosome2->next;
        currentIndex++;
    }

    if (!chromosome2) {
        cerr << "Error: Chromosome " << chromosomeIndex2 << " does not exist." << std::endl;
        return;
    }

    // Her iki kromozomun uzunluğunu hesaplar
    int length1 = 0, length2 = 0;
    GeneNode* tempGene = chromosome1->genesHead;
    while (tempGene) {
        length1++;
        tempGene = tempGene->next;
    }

    tempGene = chromosome2->genesHead;
    while (tempGene) {
        length2++;
        tempGene = tempGene->next;
    }

    // Ayırma noktalarını belirler
    int split1 = (length1) / 2; 
    int split2 = (length2) / 2; 

    // Kromozomları birleştir
    ChromosomeNode* newChromosome3 = new ChromosomeNode(); 
    ChromosomeNode* newChromosome4 = new ChromosomeNode(); 

    // Kromozom 1
    tempGene = chromosome1->genesHead;
    for (int i = 0; i < split1; ++i) { 
        newChromosome3->addGene(tempGene->gene);
        tempGene = tempGene->next;
    }
    if(length1%2==1)tempGene = tempGene->next;
    while (tempGene) { 
        newChromosome4->addGene(tempGene->gene);
        tempGene = tempGene->next;
    }

    // Kromozom 2
    tempGene = chromosome2->genesHead;
    for (int i = 0; i < split2; ++i) { 
        newChromosome4->addGene(tempGene->gene);
        tempGene = tempGene->next;
    }
    if(length2%2==1)tempGene = tempGene->next;
    while (tempGene) { 
        newChromosome3->addGene(tempGene->gene);
        tempGene = tempGene->next;
    }

    // Yeni Kromozom3'ü listeye ekle
    ChromosomeNode* tail = chromosomesHead;
    while (tail->next) {
        tail = tail->next;
    }
    tail->next = newChromosome3;
    newChromosome3->prev = tail;

    // Yeni Kromozom4'ü listeye ekle
    tail = tail->next;
    tail->next = newChromosome4;
    newChromosome4->prev = tail;

    // Dosyaya yeni kromozomlar ekliyoruz
    std::ofstream outFile(filename, ios::app); // Append mode
    if (!outFile) {
        cerr << "Error: Could not open file " << filename << " for writing." << std::endl;
        return;
    }

    // Yeni Kromozom3'ü dosyaya yaz
    GeneNode* currentGene = newChromosome3->genesHead;
    while (currentGene) {
        outFile << currentGene->gene;
        if (currentGene->next) {
            outFile << " ";
        }
        currentGene = currentGene->next;
    }
    outFile << endl;

    // Yeni Kromozom4'ü dosyaya yaz
    currentGene = newChromosome4->genesHead;
    while (currentGene) {
        outFile << currentGene->gene;
        if (currentGene->next) {
            outFile << " ";
        }
        currentGene = currentGene->next;
    }
    outFile << endl;

    outFile.close();
}

void DNA :: printOn(){

    ChromosomeNode* tempChromosome = chromosomesHead;

    while(tempChromosome){
        GeneNode* currentGene = tempChromosome->genesTail;    
        while(currentGene->gene > tempChromosome->genesHead->gene )
        {
            currentGene=currentGene->prev; 
        }
        cout<< currentGene->gene<<endl;

        tempChromosome=tempChromosome->next;

    }
}


void processOperations(const string& operationsFile, DNA& dna, const string& outputFile) {
    ifstream file(operationsFile);

    if (!file) {
        cerr << "Error: Could not open operations file " << operationsFile << endl;
        return;
    }

    string line;
    while (getline(file, line)) {
        if (line.empty()) continue;

        istringstream iss(line);
        char operationType;
        int param1, param2;

        iss >> operationType; // İşlem tipini oku ('C' veya 'M')

        if (operationType == 'C') {
            
            if (iss >> param1 >> param2) {
                dna.combineChromosomes(outputFile, param1, param2);
                cout << "Combined chromosomes " << param1 << " and " << param2 << "." << endl;
            } else {
                cerr << "Error: Invalid parameters for 'C' operation in line: " << line <<endl;
            }
        } else if (operationType == 'M') {
            
            if (iss >> param1 >> param2) {
                dna.change(outputFile, param1, param2);
                cout << "Changed gene " << param2 << " in chromosome " << param1 << "." <<endl;
            } else {
                cerr << "Error: Invalid parameters for 'M' operation in line: " << line << endl;
            }
        } else {
            cerr << "Error: Unknown operation type '" << operationType << "' in line: " << line << endl;
        }
    }

    file.close();
}