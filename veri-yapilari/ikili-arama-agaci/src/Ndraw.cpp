/**       
* @file  Ndarw.cpp
* @description : Ağac yapısını olusturuyor ve bunları linked liste atıyor
* @course  : 2. Ögretim c Grubu
* @assignment  : 2. Ödev
* @date  11.12.2024
* @author  Yunus Emre Tunçer
*/ 

#include <iostream>
#include "Ndraw.hpp"
#include"TreesNode.hpp"
#include "Global.hpp"
#include <iomanip>


using namespace std;

int i,j,pages,limit=10,currentPage=1,value[10000],save;


// Kac sayfa olacagını hesaplar
void Pagecalculator()
{
   if(dll.treeCount%10==0)
    {
        pages = dll.treeCount/10;
        limit=10;
    }    
    else
    { 
        pages = dll.treeCount/10+1;
        if (pages!=currentPage)
        {
            limit = 10;
        }
        if (pages==currentPage)
        {
            limit = dll.treeCount%10;
        }

    } 
    

}
// Yıldızları cizdirir
void drawline()
{
    Pagecalculator();
    if(dll.treeCount%10==0)
    {
        pages = dll.treeCount/10;
        limit=10;
    }    
    else
    { 
        pages = dll.treeCount/10+1;
        if (pages!=currentPage)
        {
            limit = 10;
        }
        if (pages==currentPage)
        {
            limit = dll.treeCount%10;
        }

    } 
        
    for(i=0;i<limit;i++)
    {
        cout<<"********";
        for(j=0;j<5;j++)
            cout<<" " ;   
        
    }
    
    
    
} 
// Ağacın istenildigi gibi olan ascıı degerini yazdırır
void drawValue()
{
    Pagecalculator();
    ListNode* current = dll.head;
    for(i=0;i<dll.treeCount;i++)
    {
        value[i] = current->tree->calculateSum(current->tree->root,nullptr);
        current = current->next;
    }
    save= (currentPage-1)*10;
    for(i=0;i<limit;i++)
    {
        
        
        
        cout<<"*";
        cout<<setw(6)<<value[i+save];
        cout<<"*";
        for(j=0;j<5;j++)
            cout<<" " ;
        
        
    }
    
}
//Adresin ascıı degerini yazdırır
void drawAD()
{
    ListNode* current = dll.head;
    for(i=0;i<dll.treeCount;i++)
    {
        value[i] = current->tree->getRootAsciiValue(current->tree->root);
        current = current->next;
    }
    save= (currentPage-1)*10;
    for(i=0;i<limit;i++)
    {
        
        
        
        cout<<"*";
        cout<<setw(6)<<value[i+save];
        cout<<"*";
        for(j=0;j<5;j++)
            cout<<" " ;
        
        
           
        
    }
    
}
//Adresin->next ascıı degerini yazdırır
void drawNextAD()
{
    ListNode* current = dll.head->next;
    
    for(i=0;i<dll.treeCount-1;i++)
    {
        value[i] = current->tree->getRootAsciiValue(current->tree->root);
        current = current->next;
    }
    
    
    value[dll.treeCount-1]=0;
    
    save= (currentPage-1)*10;
    for(i=0;i<limit;i++)
    {
       
        
        
        cout<<"*";
        cout<<setw(6)<<value[i+save];
        cout<<"*";
        for(j=0;j<5;j++)
            cout<<" " ;
        
        
           
        
    }
    
}

// arayüzü olusturur
void drawNodes()
{
    drawline();
    cout<<endl;
    drawAD();
    cout<<endl;
    drawline();
    cout<<endl;
    drawValue();
    cout<<endl;
    drawline();
    cout<<endl;
    drawNextAD();
    cout<<endl;
    drawline();
    cout<<endl;
    
}





