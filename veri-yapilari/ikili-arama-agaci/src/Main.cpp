/**       
* @file  Test.cpp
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
#include "Ndraw.hpp"
#include "Global.hpp"
#include "Tdraw.hpp"

using namespace std;

int  nodeindex = 1;
int saver = (currentPage-1)*10;

DoublyLinkedList dll;
BinaryTree tree;



int main() {
    
    
    // Dosyayı aç
    ifstream inputFile("Trees.txt");
    if (!inputFile.is_open()) {
        cerr << "Error: Could not open file Trees.txt" << endl;
        return 1;
    }

    // Her satırı okuyun ve çift bağlantılı listeye ikili ağaç olarak ekleyin
    string line;
    while (getline(inputFile, line)) {
        dll.addTree(line);
    }
    inputFile.close();
    ListNode* current = dll.head;
    
    



    
    
    

    
    
    
    while(true)
    {
        // arayüz ve ağac ciziminin consola yansıtılması
        system("cls");
        if(dll.treeCount!=0)
        {
            drawNodes();

            for(int i=0;i<13*(nodeindex-1);i++)
                cout<<" ";    
            cout<<"^^^^^^^^"<<endl;
            for(int i=0;i<13*(nodeindex-1);i++)
                cout<<" ";    
            cout<<"||||||||"<<endl;
            cout<<currentPage<<"   "<<nodeindex<<endl;
            drawTree(current->tree->root);
            
            cout<<endl;
            
        }

        
            
        //secilen işlemi yaptırma
        cout<<"Choose:"<<endl;
        int choose = cin.get();  
        //cık
        if(choose =='x') 
            break;
        //ileri    
        if(choose =='d')
        {
            if(currentPage!=pages || nodeindex!=limit)
                nodeindex++;
                
            if(nodeindex==11)
            {
                currentPage++;
                nodeindex=1;
            }
            if(!(currentPage==pages && nodeindex==limit))
                current = current->next;
            
            
        } 
        //geri   
        if(choose == 'a')
        {
            
            if(nodeindex!=1 ||currentPage!=1)
                nodeindex--;
                
            if(nodeindex==0 && currentPage!=1)
            {
                currentPage--;
                nodeindex=10;
            }
            if(!(currentPage==1 && nodeindex==1))
                current = current->prev;
            

        }
        //silme
        if(choose == 's')
        {
            dll.deleteTree(nodeindex+saver,"Trees.txt");
        }
        //aynalama
        if(choose == 'w')
        {
            current->tree->mirrorTree();
        }
 
    }
    
    return 0;
}