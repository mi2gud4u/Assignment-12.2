namespace Assignment_12._2
{
    internal class Program
    {
        //Definition for singly-linked list.
        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;

            }
            public ListNode AddLast(int value)
            {
                var current = this;
                while (current.next != null)
                    current = current.next;

                current.next = new ListNode(value);
                return this;

            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("----- Remove Duplicates");
            ListNode head = new ListNode(1);
            head.AddLast(2);
            head.AddLast(6);
            head.AddLast(3);
            head.AddLast(4);
            head.AddLast(5);
            head.AddLast(6);

            int val = 6;

            Console.WriteLine("Original singly-linked list:");           
            Print(head);
            Console.WriteLine($"\nNode.val to be removed: {val}");

            ListNode dummy = new ListNode(0, head);
            ListNode current = dummy;

            while (current.next != null)
            {
                if (current.next.val == val)
                {
                    // Skip the node with matching value
                    current.next = current.next.next;
                }
                else
                {
                    current = current.next;
                }
            }


            Console.WriteLine("\nModified singly-linked list:");
            Print(dummy.next);
            Console.WriteLine();
        }

        public static void Print(ListNode head)
        {
            Console.Write("head = [");

            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val);
                if (current.next != null)
                    Console.Write(",");
                current = current.next;
            }

            Console.Write("]");
        }

    }
}
