using System.Collections;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numList = new List<int>();
            Console.WriteLine("Enter your choice: ");
            char choice = Console.ReadLine()[0];
           
            switch (choice)
            {
                case 'p':
                    { printList(numList); }
                break;
                case 'A': { AddList(numList, [1, 2, 6, 5, 9, 8]); }
                    break;
                case 'L': { printMax(numList); }
                break;
                case 'S': { printMin(numList); }
                break;
                case 'M': { DisplayList(numList); }
                break;
                case 'F':
                    {
                        Console.WriteLine("Enter number to find: ");
                        int number = Convert.ToInt32(Console.ReadLine());
                        Findnumber(numList, number);
                    }
                    break;
                case 'C': { CleaeList(numList); }
                break;
                case 'Q': { Quit(); }
                break;
                case 'd': { SortIndexesDescending(numList); }
                break;
                case 'a': { SortIndxesAssending(numList); }
                break;
                default:
                    {
                        Console.WriteLine("Invalid Choice");
                    }
                    break;
            }
            
           
           

        }
        public static void printCountList(List<int> a)
        {
            Console.WriteLine($"Count is {a.Count} ");
        }
        public static void AddList(List<int> a, int[] c)
        {
            a.AddRange(c);
        }

        public static void printList(List<int> a)
        {

            for (int i = 0; i < a.Count; i++)
            {
                Console.Write($" {a[i]} ");
            }
            Console.WriteLine();

        }
        public static void DisplayList(List<int> a)
        {
            double sum = 0;
            for (int i = 0; i < a.Count; i++)
            {
                sum += a[i];
            }
            Console.WriteLine($"sum is {sum / (a.Count)} ");
        }
        public static void printMax(List<int> a)
        {
            int max = a[0];
            for (int i = 1; i < a.Count; i++)
            {
                if (a[i] > max)
                {
                    max = a[i];
                }
            }
            Console.WriteLine($"max is {max} ");

        }

        public static void printMin(List<int> a)
        {
            int min = a[0];
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] < min)
                {
                    min = a[i];
                }
            }
            Console.WriteLine($"min is {min}");
        }
        public static int Findnumber(List<int> a, int number)
        {
            bool IsFounded = false;

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] == number)
                {
                    Console.WriteLine($"number {number} is found at index{i} ");
                    IsFounded = true;
                    break;
                }
            }

            if (IsFounded == false)
            {
                Console.WriteLine($"number {number} is not Found ");
            }
            return -1;
        }
        public static void Quit()
        {
            Console.WriteLine("Press Any Key to Exit");
            Console.ReadKey();
            Environment.Exit(0);
        }

        public static void CleaeList(List<int> a)
        {
            a.Clear();
        }
        public static void SortIndxesAssending(List<int> a)
        {
            for (int i = 0; i < a.Count; i++)
            {
                for (int j = i + 1; j < a.Count; j++)
                {
                    if (a[i] < a[j])
                    {
                        int temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                }
            }

        }
        public static void SortIndexesDescending(List<int> a)
        {
            for (int i = 0; i < a.Count(); i++)
            {
                for (int j = i + 1; j < a.Count; j++)
                {
                    if ((a[i] < a[j])
                    {
                        int temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }

                }
            }
        }
    }
}
