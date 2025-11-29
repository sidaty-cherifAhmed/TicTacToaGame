
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;


public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;
    public int Height { get; set; }
    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
        Height = 1;
    }
}

public class BinaryTree
{
    public TreeNode root;
    public void BuildTree(object[] arr)//p = [1,2], q = [1,null,2]
    {
        if (arr == null || arr.Length == 0 || arr[0] == null)
        {
            root = null;
            return;
        }

        root = new TreeNode((int)arr[0]);
        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        int i = 1;
        while (i < arr.Length)
        {
            TreeNode current = queue.Dequeue();

            if (i < arr.Length && arr[i] != null)
            {
                current.left = new TreeNode((int)arr[i]);
                queue.Enqueue(current.left);
            }

            i++;

            if (i < arr.Length && arr[i] != null)
            {
                current.right = new TreeNode((int)arr[i]);
                queue.Enqueue(current.right);
            }
            i++;
        }
    }
    public void PrintTree()
    {
        PrintTree(root, "", true);
    }
    private void PrintTree(TreeNode node, string indent, bool isLeft)
    {
        if (node == null)
            return;

        Console.WriteLine(indent + (isLeft ? "├── " : "└── ") + node.val);

        indent += isLeft ? "│   " : "    ";

        PrintTree(node.left, indent, true);
        PrintTree(node.right, indent, false);
    }
}

  public class ListNode {

      public int val;
      public ListNode next;

      public ListNode(int val=0, ListNode next=null) {
          this.val = val;
          this.next = next;
      }
  }


public class Solution
{




}








class Program
{
    const int BoardSize = 3;// Magic Value
    const char Empty = '-';

    enum PlayerTurn {Player1, Player2}
    public class clsMove
    {
        public int Row { get; }
        public int Col { get; }

        public clsMove(int row, int col)
        {
            Row = row;
            Col = col;
        }
    }

    static void StartGame(char[][] board, PlayerTurn currentPlayer)
    {
        int moves = 0;

        PrintBoard(board);

        while (true)
        {
            var move = ReadMove();

            if (!TryMakeMove(board, move, ref currentPlayer))
            {
                Console.WriteLine("Invalid move, try again.");
                continue;
            }

            Console.Clear();
            PrintBoard(board);
            moves++;

            if (CheckWinner(board))
            {
                Console.WriteLine($"Game Over! Winner: {(currentPlayer == PlayerTurn.Player1 ? "Player 2 (O)" : "Player 1 (X)")}");
                break;
            }

            if (moves == 9)
            {
                Console.WriteLine("Game Over! Draw, no winner.");
                break;
            }
        }
    }

    static bool TryMakeMove(char[][] board, clsMove move, ref PlayerTurn currentPlayer)
    {
        if (board[move.Row][move.Col] != Empty)
            return false;

        board[move.Row][move.Col] = currentPlayer == PlayerTurn.Player1 ? 'X' : 'O';

        currentPlayer = currentPlayer == PlayerTurn.Player1 ? PlayerTurn.Player2 : PlayerTurn.Player1;

        return true;
    }

    static clsMove ReadMove()
    {
        int row = ReadInt("Choose row (A=1, B=2, C=3): ", 1, 3) - 1;
        int col = ReadInt("Choose column (1–3): ", 1, 3) - 1;
        return new clsMove(row, col);
    }

    static int ReadInt(string message, int min, int max)
    {
        int value;
        do
        {
            Console.Write(message);
        }
        while (!int.TryParse(Console.ReadLine(), out value) || value < min || value > max);

        return value;
    }

    static void PrintBoard(char[][] board)
    {
        Console.WriteLine("\t1\t2\t3");

        string[] rows = { "A", "B", "C" };

        for (int i = 0; i < BoardSize; i++)
        {
            Console.Write(rows[i] + "\t");

            for (int j = 0; j < BoardSize; j++)
                Console.Write(board[i][j] + "\t");

            Console.WriteLine();
        }
    }

    static bool CheckWinner(char[][] board)
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i][0] != Empty && board[i][0] == board[i][1] && board[i][1] == board[i][2]) return true;
            if (board[0][i] != Empty && board[0][i] == board[1][i] && board[1][i] == board[2][i]) return true;
        }

        if (board[0][0] != Empty && board[0][0] == board[1][1] && board[1][1] == board[2][2]) return true;
        if (board[0][2] != Empty && board[0][2] == board[1][1] && board[1][1] == board[2][0]) return true;

        return false;
    }

    static void Main()
    {
        char[][] board = new char[BoardSize][]
        {
            new char[] { Empty, Empty, Empty },
            new char[] { Empty, Empty, Empty },
            new char[] { Empty, Empty, Empty }
        };

        PlayerTurn currentPlayer = PlayerTurn.Player1;
        StartGame(board, currentPlayer);
    }

  
}



//class TimSortExample
//{
//    static void InsertionSort(int[] arr, int left, int right)
//    {
//        for (int i = left + 1; i <= right; i++)
//        {
//            int key = arr[i];
//            int j = i - 1;
//            while (j >= left && arr[j] > key)
//            {
//                arr[j + 1] = arr[j];
//                j--;
//            }
//            arr[j + 1] = key;
//        }
//    }

//    static void Merge(int[] arr, int left, int mid, int right)
//    {
//        int[] L = new int[mid - left + 1];
//        int[] R = new int[right - mid];

//        Array.Copy(arr, left, L, 0, L.Length);
//        Array.Copy(arr, mid + 1, R, 0, R.Length);

//        int i = 0, j = 0, k = left;
//        while (i < L.Length && j < R.Length)
//        {
//            if (L[i] <= R[j]) arr[k++] = L[i++];
//            else arr[k++] = R[j++];
//        }
//        while (i < L.Length) arr[k++] = L[i++];
//        while (j < R.Length) arr[k++] = R[j++];
//    }

//    public static void TimSort(int[] arr)
//    {
//        int RUN = 32;
//        int n = arr.Length;
//        for (int start = 0; start < n; start += RUN)
//        {
//            int end = Math.Min(start + RUN - 1, n - 1);
//            InsertionSort(arr, start, end);
//        }
//        for (int size = RUN; size < n; size *= 2)
//        {
//            for (int left = 0; left < n; left += 2 * size)
//            {
//                int mid = Math.Min(n - 1, left + size - 1);
//                int right = Math.Min(left + 2 * size - 1, n - 1);
//                if (mid < right) Merge(arr, left, mid, right);
//            }
//        }
//    }

//    static void Main()
//    {
//        int[] arr = { 5, 21, 7, 23, 19, 10 };
//        TimSort(arr);
//        Console.WriteLine(string.Join(", ", arr));
//    }
//}
//class IntroSortExample
//{
//    static void InsertionSort(int[] arr, int left, int right)
//    {
//        for (int i = left + 1; i <= right; i++)
//        {
//            int key = arr[i];
//            int j = i - 1;
//            while (j >= left && arr[j] > key)
//            {
//                arr[j + 1] = arr[j];
//                j--;
//            }
//            arr[j + 1] = key;
//        }
//    }

//    static int Partition(int[] arr, int low, int high)
//    {
//        int pivot = arr[high];
//        int i = low - 1;
//        for (int j = low; j < high; j++)
//        {
//            if (arr[j] <= pivot)
//            {
//                i++;
//                (arr[i], arr[j]) = (arr[j], arr[i]);
//            }
//        }
//        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
//        return i + 1;
//    }

//    static void Heapify(int[] arr, int n, int i)
//    {
//        int largest = i;
//        int l = 2 * i + 1;
//        int r = 2 * i + 2;
//        if (l < n && arr[l] > arr[largest]) largest = l;
//        if (r < n && arr[r] > arr[largest]) largest = r;
//        if (largest != i)
//        {
//            (arr[i], arr[largest]) = (arr[largest], arr[i]);
//            Heapify(arr, n, largest);
//        }
//    }

//    static void HeapSort(int[] arr, int n)
//    {
//        for (int i = n / 2 - 1; i >= 0; i--) Heapify(arr, n, i);
//        for (int i = n - 1; i >= 0; i--)
//        {
//            (arr[0], arr[i]) = (arr[i], arr[0]);
//            Heapify(arr, i, 0);
//        }
//    }

//    static void IntroSort(int[] arr, int start, int end, int maxDepth)
//    {
//        int size = end - start + 1;
//        if (size <= 16)
//        { // small array: use insertion sort
//            InsertionSort(arr, start, end);
//            return;
//        }
//        if (maxDepth == 0)
//        { // max depth reached: use heap sort
//            int[] temp = new int[size];
//            Array.Copy(arr, start, temp, 0, size);
//            HeapSort(temp, size);
//            Array.Copy(temp, 0, arr, start, size);
//            return;
//        }
//        int p = Partition(arr, start, end);
//        IntroSort(arr, start, p - 1, maxDepth - 1);
//        IntroSort(arr, p + 1, end, maxDepth - 1);
//    }

//    public static void Sort(int[] arr)
//    {
//        int maxDepth = (int)(2 * Math.Log(arr.Length));
//        IntroSort(arr, 0, arr.Length - 1, maxDepth);
//    }

//    static void Main()
//    {
//        int[] arr = { 10, 3, 15, 7, 8, 23, 74, 18 };
//        Sort(arr);
//        Console.WriteLine(string.Join(", ", arr));
//    }
//}
//class DualPivotQuickSortExample
//{
//    static void Swap(int[] arr, int i, int j)
//    {
//        int temp = arr[i]; arr[i] = arr[j]; arr[j] = temp;
//    }

//    static void DualPivotQuickSort(int[] arr, int low, int high)
//    {
//        if (low < high)
//        {
//            int pivot1 = arr[low];
//            int pivot2 = arr[high];
//            if (pivot1 > pivot2) Swap(arr, low, high);

//            pivot1 = arr[low]; pivot2 = arr[high];
//            int i = low + 1, lt = low + 1, gt = high - 1;

//            while (i <= gt)
//            {
//                if (arr[i] < pivot1)
//                {
//                    Swap(arr, i, lt); lt++; i++;
//                }
//                else if (arr[i] > pivot2)
//                {
//                    Swap(arr, i, gt); gt--;
//                }
//                else i++;
//            }

//            Swap(arr, low, lt - 1);
//            Swap(arr, high, gt + 1);

//            DualPivotQuickSort(arr, low, lt - 2);
//            DualPivotQuickSort(arr, lt, gt);
//            DualPivotQuickSort(arr, gt + 2, high);
//        }
//    }

//    static void Main()
//    {
//        int[] arr = { 24, 8, 42, 75, 29, 77, 38, 57 };
//        DualPivotQuickSort(arr, 0, arr.Length - 1);
//        Console.WriteLine(string.Join(", ", arr));
//    }
//}

