/**       
* @file  TreesNode.cpp
* @description : Ağac yapısını olusturuyor ve bunları linked liste atıyor
* @course  : 2. Ögretim c Grubu
* @assignment  : 2. Ödev
* @date  11.12.2024
* @author  Yunus Emre Tunçer
*/ 

#include <iostream>
#include <fstream>
#include <string>
#include "TreesNode.hpp"

using namespace std;


//Ağaç Düğüm Yapısı
TreeNode :: TreeNode(char value): data(value), left(nullptr), right(nullptr) {};


//Ağaç Sınıfı


    BinaryTree:: BinaryTree() : root(nullptr){};
    
    

    //ağaca bir dize ekleyin (kök olarak ilk karakter)
    void BinaryTree:: addStringToTree(const string& str) {
        if (str.empty()) return; // Boş dizeleri atla

        // İlk karakter kök olur
        if (root == nullptr) {
            root = new TreeNode(str[0]);
        }

        // Kalan karakterleri ekliyoruz
        for (size_t i = 1; i < str.length(); i++) {
            root = insert(root, str[i]);
        }
    }

    // Ağacın ascıı sıralımasını gerçekleştirir
    void BinaryTree:: inOrderTraversal(TreeNode* node) {
        if (node != nullptr) {
            inOrderTraversal(node->left);
            cout << node->data << " ";
            inOrderTraversal(node->right);
        }
    }
    // Sol ve sağ alt ağaçlara göre istenilen değeri hesaplıyoruz
    int BinaryTree::calculateSum(TreeNode* node, TreeNode* parent = nullptr) {
    if (node == nullptr) {
        return 0;
    }

    int currentValue = node->data;

    // Geçerli düğümün ebeveyninin sol çocuğu olup olmadığını kontrol edin

    if (parent != nullptr && parent->left == node) {
        currentValue *= 2; 
    }

    // Sol ve sağ alt ağaçların toplamını yinelemeli olarak hesapla
    return currentValue + calculateSum(node->left, node) + calculateSum(node->right, node);
    }
    // ağacın sol ve sagının yer degistirmesi 
void BinaryTree::mirror(TreeNode* node) {
    if (node == nullptr) {
        return;
    }
    

    // Sol ve sağ alt ağaçların yerlerini değiştir
    TreeNode* temp = node->left;
    node->left = node->right;
    node->right = temp;

    // Sol ve sağ alt ağaçları yinelemeli olarak yansıt
    mirror(node->left);
    mirror(node->right);
}


void BinaryTree::mirrorTree() {
    mirror(root);
}
//Adresin ascıı degerinin bulunması
int BinaryTree::getRootAsciiValue(TreeNode* node) {
    if (node == nullptr) {
        
            
    }
    return static_cast<int>(node->data);
}


// Çift Bağlantılı Liste Düğüm Yapısı
ListNode:: ListNode():tree(new BinaryTree()),prev(nullptr),next(nullptr){};




    DoublyLinkedList::DoublyLinkedList():head(nullptr), tail(nullptr) , treeCount(0) {}

    // Bağlantılı listeye yeni bir ağaç ekliyoruz
    void DoublyLinkedList:: addTree(const string& str) {
        ListNode* newNode = new ListNode();
        newNode->tree->addStringToTree(str);

        if (head == nullptr) {
            head = tail = newNode;
        }
        else {
            tail->next = newNode;
            newNode->prev = tail;
            tail = newNode;
        }
        treeCount++;
    }

    // Sıralı geçiş kullanarak tüm ağaçları yazdır
    void DoublyLinkedList:: printTrees() {
        ListNode* current = head;
        int treeNumber = 1;

        while (current != nullptr) {
            cout << "Tree " << treeNumber << ": ";
            current->tree->inOrderTraversal(current->tree->root);
            cout << endl;

            current = current->next;
            treeNumber++;
        }
    }

    // Ağacı sildir
    void DoublyLinkedList::deleteTree(int treeIndex, const string& fileName) {
    if (treeIndex < 1 || treeIndex > treeCount) {
        cout << "Invalid tree index." << endl;
        return;
    }

    ListNode* current = head;
    int index = 1;

   // İstenilen ağaca geç
    while (current != nullptr && index < treeIndex) {
        current = current->next;
        index++;
    }

    if (current == nullptr) return;

   // Bağlantılı liste işaretçilerini güncelle
    if (current->prev != nullptr) {
        current->prev->next = current->next;
    } else {
        head = current->next;
    }

    if (current->next != nullptr) {
        current->next->prev = current->prev;
    } else {
        tail = current->prev;
    }

    // Belleği boşalt
    delete current->tree;
    delete current;
    treeCount--;

    // TXT dosyasını güncelle
    updateFile(fileName, treeIndex);

    cout << "Tree " << treeIndex << " deleted successfully." << endl;
}
// TXT dosyasını güncelle
void DoublyLinkedList::updateFile(const string& fileName, int treeIndex) {
    ifstream inputFile(fileName);
    if (!inputFile.is_open()) {
        cerr << "Error: Could not open file " << fileName << endl;
        return;
    }

    ofstream tempFile("temp.txt");
    if (!tempFile.is_open()) {
        cerr << "Error: Could not create temp file." << endl;
        return;
    }

    string line;
    int index = 1;

    // Silinen ağaca karşılık gelen satır dışındaki tüm satırları yaz
    while (getline(inputFile, line)) {
        if (index != treeIndex) {
            tempFile << line << endl;
        }
        index++;
    }

    inputFile.close();
    tempFile.close();

    // Orijinal dosyayı güncellenen dosyayla değiştir
    remove(fileName.c_str());
    rename("temp.txt", fileName.c_str());
}

