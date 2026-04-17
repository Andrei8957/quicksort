namespace _1_zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            QuickSort(arr, 0, arr.Length - 1);
            Console.WriteLine(string.Join(" ", arr));
        }
        static void QuickSort(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int pivot = arr[(left + right) / 2];
            int index = Partition(arr, left, right, pivot);

            QuickSort(arr, left, index - 1);
            QuickSort(arr, index, right);
        }
        static int Partition(int[] arr, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (arr[left] < pivot) left++;
                while (arr[right] > pivot) right--;

                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++;
                    right--;
                }
            }
            return left;
        }
    }
}
