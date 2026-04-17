namespace _8_zad
{
    class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }
    }

    class Program
    {
        static void Main()
        {
            List<Student> students = new List<Student>
        {
            new Student { Name="Ivan", Grade=5 },
            new Student { Name="Maria", Grade=6 },
            new Student { Name="Petar", Grade=5 },
            new Student { Name="Gergana", Grade=4 }
        };

            QuickSort(students, 0, students.Count - 1);

            foreach (var s in students)
                Console.WriteLine($"{s.Name}: {s.Grade}");
        }

        static void QuickSort(List<Student> arr, int left, int right)
        {
            if (left >= right) return;
            Student pivot = arr[(left + right) / 2];
            int index = Partition(arr, left, right, pivot);
            QuickSort(arr, left, index - 1);
            QuickSort(arr, index, right);
        }

        static int Partition(List<Student> arr, int left, int right, Student pivot)
        {
            while (left <= right)
            {
                while (Compare(arr[left], pivot) < 0) left++;
                while (Compare(arr[right], pivot) > 0) right--;
                if (left <= right)
                {
                    (arr[left], arr[right]) = (arr[right], arr[left]);
                    left++; right--;
                }
            }
            return left;
        }

        static int Compare(Student a, Student b)
        {
           
            if (a.Grade != b.Grade) return b.Grade.CompareTo(a.Grade);
          
            return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
        }
    }
}
