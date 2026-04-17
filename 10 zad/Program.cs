using System.Diagnostics;

namespace _10_zad
{
    internal class Program
    {
        static void Main()
        {
            int N = 10000; 
            Random rnd = new Random();
            int[] original = Enumerable.Range(0, N).Select(x => rnd.Next(0, 100000)).ToArray();

            int[] quickArr = (int[])original.Clone();
            int[] mergeArr = (int[])original.Clone();

            Stopwatch sw = new Stopwatch();

          
            sw.Start();
            QuickSort(quickArr, 0, quickArr.Length - 1);
            sw.Stop();
            long quickTime = sw.ElapsedMilliseconds;

          
            sw.Restart();
            MergeSort(mergeArr, 0, mergeArr.Length - 1);
            sw.Stop();
            long mergeTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"Резултати за {N} елемента:");
            Console.WriteLine($"QuickSort: {quickTime} ms");
            Console.WriteLine($"MergeSort: {mergeTime} ms");
        }

 
        static void QuickSort(int[] arr, int left, int right)
        {
            if (left >= right) return;
            int pivot = arr[(left + right) / 2];
            int i = left, j = right;
            while (i <= j)
            {
                while (arr[i] < pivot) i++;
                while (arr[j] > pivot) j--;
                if (i <= j) { (arr[i], arr[j]) = (arr[j], arr[i]); i++; j--; }
            }
            QuickSort(arr, left, j);
            QuickSort(arr, i, right);
        }

     
        static void MergeSort(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);
                Merge(arr, left, mid, right);
            }
        }

        static void Merge(int[] arr, int left, int mid, int right)
        {
            int[] leftArr = arr.Skip(left).Take(mid - left + 1).ToArray();
            int[] rightArr = arr.Skip(mid + 1).Take(right - mid).ToArray();
            int i = 0, j = 0, k = left;
            while (i < leftArr.Length && j < rightArr.Length)
                arr[k++] = leftArr[i] <= rightArr[j] ? leftArr[i++] : rightArr[j++];
            while (i < leftArr.Length) arr[k++] = leftArr[i++];
            while (j < rightArr.Length) arr[k++] = rightArr[j++];
        }
    }
}
