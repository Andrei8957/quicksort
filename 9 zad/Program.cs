namespace _9_zad
{
    internal class Program
    {
        static int steps = 0;

        static void Main()
        {
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            Console.WriteLine("Начално състояние: " + string.Join(" ", arr));

            QuickSort(arr, 0, arr.Length - 1);

            Console.WriteLine("\nКраен резултат: " + string.Join(" ", arr));
            Console.WriteLine($"Общ брой стъпки (размени): {steps}");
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
                    steps++;
                    Console.WriteLine($"Стъпка {steps}: {string.Join(" ", arr)}");
                    left++;
                    right--;
                }
            }
            return left;
        }
    }
}
