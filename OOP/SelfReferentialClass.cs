// Self Referential Class
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        Node first = null;
        Node last = null;
        foreach (string value in input)
        {
            Node node = new Node(int.Parse(value));
            if (first == null)
                first = node;
            else
                last.next = node;
            last = node;
        }

        Node current = first;
        while (current != null)
        {
            if (current != first) Console.Write(" ");
            Console.Write(current.data);
            current = current.next;
        }
    }
}

class Node
{
    public int data;
    public Node next;

    public Node(int data)
    {
        this.data = data;
        next = null;
    }
}
