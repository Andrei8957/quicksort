namespace _3_zad
{
    internal class Program
    {
        static void Main()
        {
            string[] arr = Console.ReadLine().Split();
            QuickSort(arr, 0, arr.Length - 1);
            Console.WriteLine(string.Join(" ", arr));
        }

        static void QuickSort(string[] arr, int left, int right)
        {
            if (left >= right) return;
            string pivot = arr[(left + right) / 2];
            int index = Partition(arr, left, right, pivot);
            QuickSort(arr, left, index - 1);
            QuickSort(arr, index, right);
        }

        static int Partition(string[] arr, int left, int right, string pivot)
        {
            while (left <= right)
            {
                while (string.Compare(arr[left], pivot, StringComparison.Ordinal) < 0) left++;
                while (string.Compare(arr[right], pivot, StringComparison.Ordinal) > 0) right--;
                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++; right--;
                }
            }
            return left;
        }
    }
}
