namespace Excercise06
{
    internal class Excercise06
    {
        static void Main()
        {
            Ex1_1();
            Ex1_2();
            Ex2();
        }
        static void Ex1_1()
        {
            int[][] a = new int[4][];
            a[0] = new int[5] { 1, 1, 1, 1, 1 };
            a[1] = new int[2] { 2, 2 };
            a[2] = new int[4] { 3, 3, 3, 3 };
            a[3] = new int[2] { 4, 4 };

            int rows = a.Length;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < a[i].Length; j++)
                    Console.Write($"{a[i][j]}\t");
                Console.WriteLine();
            }
        }
        static void Ex1_2()
        {
            Console.Write("Nhap so dong cua mang jagged: ");
            int rows = int.Parse(Console.ReadLine());
            int[][] a = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"Nhap so cot cua dong thu {i}: ");
                int cols = int.Parse(Console.ReadLine()); //Convert.ToInt32(Console.ReadLine());
                a[i] = new int[cols];
            }
            //Random and Print
            Random random = new Random();
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < a[i].Length; j++)
                {
                    a[i][j] = random.Next(1, 100);

                    Console.Write($"{a[i][j]}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\nThe largest number.");
            Thebiggestnumber(a);
            SortEachRow(a);
            PrintPrimes(a);

            Console.Write("\nEnter a number to search: ");
            int search = int.Parse(Console.ReadLine());
            SearchNumber(a, search);
        }
        static void Thebiggestnumber(int[][] a)
        {
            int max_arr = a[0][0];
            for (int i = 0; i < a.Length; i++)
            {
                int max_row = a[i][0];
                for (int j = 1; j < a[i].Length; j++)
                {
                    if (max_row < a[i][j])
                        max_row = a[i][j];
                }
                Console.WriteLine($"The largest number of row {i} is {max_row}");
                if (max_arr < max_row)
                    max_arr = max_row;
            }
            Console.WriteLine($"The Largest number of the whole array is {max_arr}");
        }
        static void SortEachRow(int[][] a)
        {
            Console.WriteLine("\nArray after sorting each row ascending:");
            for (int i = 0; i < a.Length; i++)
            {
                Array.Sort(a[i]);
                for (int j = 0; j < a[i].Length; j++)
                {
                    Console.Write($"{a[i][j]}\t");
                }
                Console.WriteLine();
            }
        }
        static void PrintPrimes(int[][] a)
        {
            Console.WriteLine("\nPrime numbers in the array:");
            bool found = false;
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < a[i].Length; j++)
                {
                    if (IsPrime(a[i][j]))
                    {
                        Console.Write($"{a[i][j]} ");
                        found = true;
                    }
                }
            }
            if (!found) Console.WriteLine("None");
            else Console.WriteLine();
        }
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }
        static void SearchNumber(int[][] a, int target)
        {
            Console.WriteLine($"\nSearching for {target}:");
            bool found = false;
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < a[i].Length; j++)
                {
                    if (a[i][j] == target)
                    {
                        Console.WriteLine($"Found at row {i}, column {j}");
                        found = true;
                    }
                }
            }
            if (!found)
                Console.WriteLine("Not found in the array.");
        }
        static void Ex2()
        {
            Member[][] groups = InitializeData();

            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Print all members");
                Console.WriteLine("2. Find member by ID");
                Console.WriteLine("3. Member with highest tasks");
                Console.WriteLine("4. Exit");
                Console.Write("Choose: ");

                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        PrintAll(groups);
                        break;
                    case 2:
                        Console.Write("Enter ID: ");
                        int id = int.Parse(Console.ReadLine());
                        FindByID(groups, id);
                        break;
                    case 3:
                        FindMaxTasks(groups);
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
        static Member[][] InitializeData()
        {
            return new Member[][]
            {
                new Member[]
                {
                    new Member(1, "A", 10),
                    new Member(2, "B", 15),
                    new Member(3, "C", 8),
                    new Member(4, "D", 12),
                    new Member(5, "E", 7)
                },
                new Member[]
                {
                    new Member(6, "F", 9),
                    new Member(7, "G", 11),
                    new Member(8, "H", 5)
                },
                new Member[]
                {
                    new Member(9, "I", 14),
                    new Member(10, "J", 20),
                    new Member(11, "K", 16),
                    new Member(12, "L", 6),
                    new Member(13, "M", 17),
                    new Member(14, "N", 4)
                }
            };
        }
        static void PrintAll(Member[][] groups)
        {
            for (int i = 0; i < groups.Length; i++)
            {
                Console.WriteLine($"\nGroup {i + 1}:");
                foreach (var member in groups[i])
                {
                    member.PrintInfo();
                }
            }
        }
        static void FindByID(Member[][] groups, int id)
        {
            foreach (var group in groups)
            {
                foreach (var member in group)
                {
                    if (member.ID == id)
                    {
                        member.PrintInfo();
                        return;
                    }
                }
            }
            Console.WriteLine("No member with that ID.");
        }
        static void FindMaxTasks(Member[][] groups)
        {
            Member best = null;
            foreach (var group in groups)
            {
                foreach (var member in group)
                {
                    if (best == null || member.CompletedTasks > best.CompletedTasks)
                        best = member;
                }
            }
            Console.WriteLine("\nMember with highest tasks:");
            best.PrintInfo();
        }
        class Member
        {
            public int ID { get; set; }
            public string FullName { get; set; }
            public int CompletedTasks { get; set; }

            public Member(int id, string fullName, int tasks)
            {
                ID = id;
                FullName = fullName;
                CompletedTasks = tasks;
            }
            public void PrintInfo()
            {
                Console.WriteLine($"ID: {ID}, Name: {FullName}, Tasks: {CompletedTasks}");
            }
        }
    }
}
   
