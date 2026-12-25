/**       
* @ Test.cpp 
* @ Main fonksiyonu bulunuyor ve Dna.cpp komutlarını calıştırıyor
* @ 2. Ögretim C grubu  
* @ 1. ödev
* @ 09.11.2024 
* @ Yunus Emre Tuncer
*/ 



#include "Dna.hpp"
#include<iostream>

using namespace std;

int main() {
    DNA dna;

    dna.loadFromFile("Dna.txt");
    

    int choose=0,index1,index2;
    do {
    // Display the menu
    cout << "****************************" <<endl;
    cout << "Choose an operation (1-5):" << endl;
    cout << "1. Combine" << endl;
    cout << "2. Mutation" << endl;
    cout << "3. Print on screen" << endl;
    cout << "4. Auto operations" << endl;
    cout << "5. Exit" << endl;
    cout << "****************************" <<endl;
    cin >> choose;

    // Process the user's choice
    switch (choose) {
        case 1:
            cout << "Choose chromosome 1:" << endl;
            cin >> index1;
            cout << "Choose chromosome 2:" << endl;
            cin >> index2;

            dna.combineChromosomes("Dna.txt", index1, index2);
            break;
        case 2:
            cout << "Choose Chromosome:" << endl;
            cin >> index1;
            cout << "Choose Gene:" << endl;
            cin >> index2;

            dna.change("Dna.txt", index1, index2);
            break;
        case 3:
            dna.printOn();
            break;
        case 4:
            processOperations("Operations.txt", dna, "Dna.txt");
            break;
        case 5:
            cout << "Exiting the program. Goodbye!" << endl;
            break;
        default:
            cout << "Invalid choice. Please select a valid option (1-5)." << endl;
            break;
    }

    cout << endl; // Add some spacing for better readability
} while (choose != 5);

    return 0;
}