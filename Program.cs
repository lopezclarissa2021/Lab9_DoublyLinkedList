using System;
using Lab9_DoublyLinkedList;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Lab 9: Doubly Linked List ===");

        // Part C — Test Your List
        var list = new DoublyLinkedList<int>();

        // Add nodes using AddFirst and AddLast
        Console.WriteLine("\nAdding elements...");
        var n10 = list.AddFirst(10);  // List: 10
        var n20 = list.AddLast(20);   // List: 10 -> 20
        var n5 = list.AddFirst(5);   // List: 5 -> 10 -> 20
        var n30 = list.AddLast(30);   // List: 5 -> 10 -> 20 -> 30
        var n0 = list.AddFirst(0);   // List: 0 -> 5 -> 10 -> 20 -> 30

        Console.WriteLine($"Count: {list.Count}");

        // Print forward and backward
        Console.WriteLine("\nTraverse Forward:");
        list.TraverseForward();

        Console.WriteLine("\nTraverse Backward:");
        list.TraverseBackward();

        // Remove one node (head, middle, and tail examples)
        Console.WriteLine("\nRemoving the head (0)...");
        list.Remove(list.Head);
        list.TraverseForward();
        list.TraverseBackward();
        Console.WriteLine($"Count: {list.Count}");

        Console.WriteLine("\nRemoving a middle node (20)...");
        var middle = list.FindFirst(v => v == 20);
        list.Remove(middle);
        list.TraverseForward();
        list.TraverseBackward();
        Console.WriteLine($"Count: {list.Count}");

        Console.WriteLine("\nRemoving the tail (30)...");
        list.Remove(list.Tail);
        list.TraverseForward();
        list.TraverseBackward();
        Console.WriteLine($"Count: {list.Count}");

        // Final check: remove remaining nodes
        Console.WriteLine("\nRemoving remaining nodes...");
        list.Remove(list.Head); // removes 5
        list.Remove(list.Head); // removes 10
        list.TraverseForward();
        list.TraverseBackward();
        Console.WriteLine($"Count: {list.Count}");
    }
}
