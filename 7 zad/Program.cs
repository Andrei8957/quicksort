namespace _7_zad
{
    internal class Program
    {
        
            static void Main()
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return;

                int[] arr = Array.ConvertAll(input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), int.Parse);
                QuickSortIterative(arr, 0, arr.Length - 1);
                Console.WriteLine(string.Join(" ", arr));
            }

            static void QuickSortIterative(int[] arr, int left, int right)
            {
                if (left >= right) return;

                Stack<(int, int)> stack = new Stack<(int, int)>();
                stack.Push((left, right));

                while (stack.Count > 0)
                {
                    var (l, r) = stack.Pop();

                    
                    int i = l;
                    int j = r;
                    int pivot = arr[l + (r - l) / 2];

                    while (i <= j)
                    {
                        while (arr[i] < pivot) i++;
                        while (arr[j] > pivot) j--;

                        if (i <= j)
                        {
                            (arr[i], arr[j]) = (arr[j], arr[i]);
                            i++;
                            j--;
                        }
                    }

                    
                    if (l < j) stack.Push((l, j));
                    if (i < r) stack.Push((i, r));
                }
            }
    }
}
