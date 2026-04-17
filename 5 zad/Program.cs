namespace _5_zad
{
    internal class Program
    {
        static void Main()
        {
            List<int> list = new List<int>();
            string input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                foreach (var x in input.Split())
                    list.Add(int.Parse(x));
            }

            if (list.Count > 0)
                QuickSort(list, 0, list.Count - 1);

            Console.WriteLine(string.Join(" ", list));
        }

        static void QuickSort(List<int> list, int left, int right)
        {
            if (left >= right) return;

            int pivot = list[(left + right) / 2];
            int index = Partition(list, left, right, pivot);

            QuickSort(list, left, index - 1);
            QuickSort(list, index, right);
        }

        static int Partition(List<int> list, int left, int right, int pivot)
        {
            while (left <= right)
            {
                while (list[left] < pivot) left++;
                while (list[right] > pivot) right--;

                if (left <= right)
                {
                    int temp = list[left];
                    list[left] = list[right];
                    list[right] = temp;
                    left++;
                    right--;
                }
            }
            return left;
        }
    }
}
