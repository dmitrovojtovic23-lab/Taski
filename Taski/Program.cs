namespace Taski
{
    class Program
    {
        static void Main(string[] args)
        {
            //завдання 5
            int[] numbers = { 5, 3, 9, 3, 5, 7, 1, 9, 2 };
            Console.WriteLine(string.Join(", ", numbers));
            var removeDuplicatesTask = Task.Run(() =>
            {
                return numbers.Distinct().ToArray();
            });
            var sortTask = removeDuplicatesTask.ContinueWith(prevTask =>
            {
                var sorted = prevTask.Result.OrderBy(n => n).ToArray();
                return sorted;
            });
            var binarySearchTask = sortTask.ContinueWith(prevTask =>
            {
                Console.Write("\nВведіть число для пошуку: ");
                int value = int.Parse(Console.ReadLine()!);
                int index = Array.BinarySearch(prevTask.Result, value);
                Console.WriteLine(string.Join(", ", prevTask.Result));
                if (index >= 0)
                    Console.WriteLine($"Значення {value} знайдено за індексом {index}");
                else
                    Console.WriteLine($"Значення {value} не знайдено");
            });
            binarySearchTask.Wait();
        }
    }
}