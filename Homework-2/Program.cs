namespace Homework_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task1

            //Console.WriteLine("Enter number:");
            //int number = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($" {number} * {i} = {number * i}");
            //}

            #endregion

            #region task2

            //Console.WriteLine("Enter number:");
            //int limit = int.Parse(Console.ReadLine());
            //int sum = 0;
            //for (int i = 2; i <= limit; i+=2) {
            //    sum += i;
            //}
            //Console.WriteLine($"sum of even nums is : {sum}");

            #endregion

            #region task3

            int secretNum = 7;
            int guess = 0;
            Console.WriteLine("guess secret number between 1-10!");

            while(guess != secretNum)
            {
                Console.WriteLine("enter number:");
                guess = int.Parse(Console.ReadLine());

                if (guess == secretNum)
                {
                    Console.WriteLine("congrats, you guessed the correct number!");
                }
                else
                {
                    Console.WriteLine("wrong number, try again!");
                }
            }

            #endregion
        }
    }
}
