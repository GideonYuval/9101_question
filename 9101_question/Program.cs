using System;

namespace _9101_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Comprehensive Execution & Test Validation Harness
            // ==========================================

            Console.WriteLine("--- Testing 9101: OppositeSequences ---");

            // Part A: Test Width
            Console.WriteLine("\nPart A: Testing Width(lst, num):");
            Node<int> widthList = Arr2List(new int[] { -9, -1, 1, 22, 10, -2, 9, -10, 4 });
            Console.WriteLine($"List: {widthList}");
            Console.WriteLine($"  Width(lst, 9):   Expected = 7,  Actual = {Width(widthList, 9)}");
            Console.WriteLine($"  Width(lst, -9):  Expected = 7,  Actual = {Width(widthList, -9)}");
            Console.WriteLine($"  Width(lst, -1):  Expected = 2,  Actual = {Width(widthList, -1)}");
            Console.WriteLine($"  Width(lst, 10):  Expected = 4,  Actual = {Width(widthList, 10)}");
            Console.WriteLine($"  Width(lst, -10): Expected = 4,  Actual = {Width(widthList, -10)}");
            Console.WriteLine($"  Width(lst, 22):  Expected = -1, Actual = {Width(widthList, 22)}");

            // Part B: Test Longest
            Console.WriteLine("\nPart B: Testing Longest(lst):");
            Node<int> l1 = Arr2List(new int[] { -9, -1, 1, 22, 10, -2, 9, -10, 4 });
            Console.WriteLine($"  Longest (-9->-1->1->22->10->-2->9->-10->4): Expected = 7,  Actual = {Longest(l1)}");

            Node<int> l2 = Arr2List(new int[] { 17, 3, 1, -4, 5, 6, 4, -3, 7, 23, -99 });
            Console.WriteLine($"  Longest (17->3->1->-4->5->6->4->-3->7->23->-99): Expected = 7,  Actual = {Longest(l2)}");

            Node<int> l3 = Arr2List(new int[] { 5, -3, 2, -5 });
            Console.WriteLine($"  Longest (5->-3->2->-5): Expected = 4,  Actual = {Longest(l3)}");

            Node<int> l4 = Arr2List(new int[] { 3, -3 });
            Console.WriteLine($"  Longest (3->-3): Expected = 2,  Actual = {Longest(l4)}");

            Node<int> l5 = Arr2List(new int[] { 1, 2, 3 });
            Console.WriteLine($"  Longest (1->2->3): Expected = -1, Actual = {Longest(l5)}");

            Console.WriteLine($"  Longest (null): Expected = -1, Actual = {Longest(null)}");
        }

        // Unified Array to List
        public static Node<T> Arr2List<T>(T[] arr)
        {
            if (arr == null || arr.Length == 0) return null;

            Node<T> head = new Node<T>(arr[0]);
            Node<T> last = head;

            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<T>(arr[i]));
                last = last.GetNext();
            }

            return head;
        }

        // Part A
        // An "opposite sequence" is a contiguous sublist starting at some number and ending at its opposite (-num).
        // Constraints: Do not use arrays or any data structure other than linked lists.
        // All values in lst are non-zero integers and are distinct.
        // Receives lst and a non-zero integer num that appears in lst.
        // Returns the length (inclusive of both endpoints) of the opposite sequence that starts or ends with num.
        // If -num does not appear in lst, returns -1.
        // param1 : Node<int> (lst)
        // param2 : int (num)
        // return : int
        // examples (for lst: ->-9->-1->1->22->10->-2->9->-10->4):
        //   num:  9  =>  7  (-9, -1, 1, 22, 10, -2, 9)
        //   num: -9  =>  7  (-9, -1, 1, 22, 10, -2, 9)
        //   num: -1  =>  2  (-1, 1)
        //   num:  10 =>  4  (10, -2, 9, -10)
        //   num: -10 =>  4  (10, -2, 9, -10)
        //   num:  22 => -1  (-22 is not in lst)
        public static int Width(Node<int> lst, int num)
        {
            return 0;
        }

        // Part B
        // Returns the length of the longest opposite sequence in lst.
        // If no opposite sequence exists in lst (or lst is empty), returns -1.
        // You may use the Width method from Part A.
        // param : Node<int> (lst)
        // return : int
        // examples:
        //   lst: ->-9->-1->1->22->10->-2->9->-10->4         =>  7  (-9, -1, 1, 22, 10, -2, 9)
        //   lst: ->17->3->1->-4->5->6->4->-3->7->23->-99    =>  7  (3, 1, -4, 5, 6, 4, -3)
        //   lst: ->5->-3->2->-5                             =>  4  (5, -3, 2, -5)
        //   lst: ->3->-3                                    =>  2  (3, -3)
        //   lst: ->1->2->3                                  => -1  (no opposite pairs)
        //   lst: null                                       => -1  (empty list)
        public static int Longest(Node<int> lst)
        {
            return 0;
        }
    }
}