#include <iostream>
#include <fstream>
#include <sstream>
#include <string>
#pragma once

using namespace std;


struct TreeNode {
    char data;
    TreeNode* left;
    TreeNode* right;

    TreeNode(char value);
};


class BinaryTree {
public:
    TreeNode* root;
    
    TreeNode* insert(TreeNode* node, char value) {
    if (node == nullptr) {
        return new TreeNode(value);
    }
    

    

    if (value < node->data) {
        node->left = insert(node->left, value);
    }
    else {
        node->right = insert(node->right, value);
    }
    return node;
    }
    TreeNode* getRoot() const {
        return root;
    }
    BinaryTree();
    
   

    
    void addStringToTree(const string& str);
    
    void inOrderTraversal(TreeNode* node) ;
    int calculateSum(TreeNode* node, TreeNode* parent) ;
    void mirror(TreeNode* node);
    void mirrorTree();
    int getRootAsciiValue(TreeNode* node);
    
    
};


struct ListNode {
    BinaryTree* tree;  
    ListNode* prev;
    ListNode* next;

    ListNode();
    
};


class DoublyLinkedList {
public:
    ListNode* head;
    ListNode* tail;
    int treeCount;
    

    DoublyLinkedList();

    
    void addTree(const string& str) ;

   
    void printTrees();
    void deleteTree(int treeIndex, const string& fileName);
    void updateFile(const string& fileName, int treeIndex);
};