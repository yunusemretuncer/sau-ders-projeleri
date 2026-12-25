/**       
* @file  Tdraw.cpp
* @description : Ağac yapısını olusturuyor ve bunları linked liste atıyor
* @course  : 2. Ögretim c Grubu
* @assignment  : 2. Ödev
* @date  11.12.2024
* @author Yunus Emre Tunçer
*/ 

#include <iostream>
#include <iomanip>
#include <vector>
#include <cmath>
#include "TreesNode.hpp"
#include "Global.hpp"

using namespace std;

void drawTree(TreeNode* node, int row = 0, int col = 40, vector<vector<string>>* canvas = nullptr, int gap = 20) {
    // İlk çağrı için tuvali başlat
    static vector<vector<string>> localCanvas(20, vector<string>(80, " "));
    if (!canvas) {
        canvas = &localCanvas;
        for (auto& line : localCanvas) fill(line.begin(), line.end(), ' '); // Reset canvas
    }

    if (node == nullptr || row >= static_cast<int>(localCanvas.size())) {
        return;
    }

    // Geçerli düğümün verilerini tuvale yerleştir
    (*canvas)[row][col] = node->data;

    // Dalları çizin ve sol ve sağ çocukları yinelemeli olarak işleyin
    if (node->left) {
        (*canvas)[row + 1][col - gap / 2] = '/';
        drawTree(node->left, row + 2, col - gap, canvas, gap / 2);
    }
    if (node->right) {
        (*canvas)[row + 1][col + gap / 2] = '\\';
        drawTree(node->right, row + 2, col + gap, canvas, gap / 2);
    }

    // Tuvali yalnızca üst düzey çağrı tamamlandıktan sonra yazdırın

    if (row == 0) {
        for (const auto& line : *canvas) {
            for (const auto& ch : line) {
                cout << ch;
            }
            cout << endl;
        }
        // Gelecekteki aramalar için tuvali temizle
        for (auto& line : localCanvas) fill(line.begin(), line.end(), ' ');
    }
}

// bütün agaçları cizdirme en basta hepsini dogru cizdiryor mu diye kontrol etmek icin kullandım
void scratch(DoublyLinkedList& dll) {
    ListNode* current = dll.head;
    int treeNumber = 1;

    while (current != nullptr) {
        cout << "\nTree " << treeNumber << ":\n";
        drawTree(current->tree->root);
        cout << endl;

        current = current->next;
        treeNumber++;
    }
}