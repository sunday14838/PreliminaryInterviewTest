namespace PreliminaryInterviewTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;
            Console.WriteLine(name);
            Console.WriteLine(age);
            Console.WriteLine(isAdmin);

            Console.Write("Enter an integer of your choice: ");
            int userInput = Convert.ToInt32(Console.ReadLine());
            if (userInput % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            int[] arrayyNum = { 2, 4, 6, 8, 10 };
            Console.WriteLine("Sum of all the numbers is " + arrayyNum.Sum());
            Console.WriteLine("Numbers in the array:");
            foreach (int number in arrayyNum)
            {
                Console.WriteLine(number);
            }

            static void Greet(string name)
            {
                Console.WriteLine($"Hello, {name}!");
            }
            Greet("Alice");
        }
    }
}
