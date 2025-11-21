using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
Ref:

A doubly linked list addresses key limitations of singly linked lists by enabling efficient bidirectional traversal and constant-time deletion with a direct node reference. In a singly linked list, removing a node typically requires finding its predecessor, which can be O(n) unless you track extra pointers. Doubly linked lists store both Prev and Next references, so once you have the node, you can splice it out in O(1) by updating its neighbors. Bidirectional traversal also simplifies features like reverse iteration, backtracking, and stable operations at both ends when you maintain Head and Tail. The trade-offs include increased memory per node (one extra pointer/reference) and more complex insertion and deletion, because you must correctly maintain both directions to avoid broken links. There’s also a slightly higher risk of bugs due to the extra bookkeeping. In systems programming and UX features, these costs are often justified. Real-world examples where doubly linked lists shine include browser history (back/forward navigation), text editors’ cursor movement and undo/redo stacks with branching, media playlists that support next/previous operations, and LRU caches where moving nodes between positions efficiently is valuable.
*/


namespace Lab9_DoublyLinkedList
{
    // Part A — Define a Node
    public class DoublyNode<T>
    {
        public T Data { get; set; }
        public DoublyNode<T>? Next { get; set; }
        public DoublyNode<T>? Prev { get; set; }

        public DoublyNode(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }

        public override string ToString() => Data?.ToString() ?? "null";
    }

    // Part B — Implement a Doubly Linked List
    public class DoublyLinkedList<T>
    {
        public DoublyNode<T>? Head { get; private set; }
        public DoublyNode<T>? Tail { get; private set; }

        public int Count { get; private set; }

        // AddFirst — insert a new node at the head
        public DoublyNode<T> AddFirst(T data)
        {
            var node = new DoublyNode<T>(data);

            if (Head == null)
            {
                Head = node;
                Tail = node;
            }
            else
            {
                node.Next = Head;
                Head.Prev = node;
                Head = node;
            }

            Count++;
            return node;
        }

        // AddLast — insert a new node at the tail
        public DoublyNode<T> AddLast(T data)
        {
            var node = new DoublyNode<T>(data);

            if (Tail == null)
            {
                Head = node;
                Tail = node;
            }
            else
            {
                node.Prev = Tail;
                Tail.Next = node;
                Tail = node;
            }

            Count++;
            return node;
        }

        // Remove — remove a given node by adjusting Prev and Next references
        public bool Remove(DoublyNode<T>? node)
        {
            if (node == null) return false;

            // If removing head
            if (node == Head)
            {
                Head = node.Next;
            }

            // If removing tail
            if (node == Tail)
            {
                Tail = node.Prev;
            }

            // Bridge neighbors
            if (node.Prev != null)
            {
                node.Prev.Next = node.Next;
            }

            if (node.Next != null)
            {
                node.Next.Prev = node.Prev;
            }

            // Clear removed node’s pointers
            node.Prev = null;
            node.Next = null;

            if (Count > 0) Count--;
            return true;
        }

        // TraverseForward — print all node values from head to tail
        public void TraverseForward()
        {
            var current = Head;
            Console.Write("[Head -> ");
            while (current != null)
            {
                Console.Write($"{current}");
                current = current.Next;
                if (current != null) Console.Write(" -> ");
            }
            Console.WriteLine(" -> Tail]");
        }

        // TraverseBackward — print all node values from tail to head
        public void TraverseBackward()
        {
            var current = Tail;
            Console.Write("[Tail -> ");
            while (current != null)
            {
                Console.Write($"{current}");
                current = current.Prev;
                if (current != null) Console.Write(" -> ");
            }
            Console.WriteLine(" -> Head]");
        }

        // Optional: find the first node matching a value (for testing removals)
        public DoublyNode<T>? FindFirst(Func<T, bool> predicate)
        {
            var current = Head;
            while (current != null)
            {
                if (predicate(current.Data)) return current;
                current = current.Next;
            }
            return null;
        }
    }
}
