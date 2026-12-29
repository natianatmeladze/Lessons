namespace Homework_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task1

            //Console.WriteLine("Score 1: ");
            //bool ok1 = int.TryParse(Console.ReadLine(), out int s1);

            //Console.WriteLine("Score 2: ");
            //bool ok2 = int.TryParse(Console.ReadLine(), out int s2);

            //Console.WriteLine("Score 3: ");
            //bool ok3 = int.TryParse(Console.ReadLine(), out int s3);

            //bool IsValidScore(int score)
            //{
            //    if (score >= 0 && score <= 100)
            //        return true;

            //    return false;
            //}

            //if (ok1 && ok2 && ok3 && IsValidScore(s1) && IsValidScore(s2) && IsValidScore(s3))
            //{
            //    double avg = CalculateAverage(s1, s2, s3);
            //    string grade = GetGrade(avg);
            //    bool passed = IsPassed(avg);

            //    Console.WriteLine("Average: " + avg);
            //    Console.WriteLine("Grade: " + grade);

            //    if (passed)
            //        Console.WriteLine("Status: Passed");
            //    else
            //        Console.WriteLine("Status: Failed");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid score!");
            //}

            #endregion

            #region task2

            //Console.WriteLine("Enter an integer: ");
            //bool ok = int.TryParse(Console.ReadLine(), out int number);

            //bool IsPositive(int n)
            //{
            //    if (n > 0)
            //        return true;

            //    return false;
            //}

            //if (ok)
            //{
            //    Console.WriteLine("Positive: " + IsPositive(number));
            //    Console.WriteLine("Even: " + IsEven(number));
            //    Console.WriteLine("Prime: " + IsPrime(number));
            //    Console.WriteLine("Digits: " + CountDigits(number));
            //    Console.WriteLine("Reversed: " + ReverseNumber(number));
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!");
            //}

            #endregion
        }

        static double CalculateAverage(int a, int b, int c)
        {
            return (a + b + c) / 3.0;
        }

        static string GetGrade(double avg)
        {
            if (avg >= 91) return "A";
            if (avg >= 81) return "B";
            if (avg >= 71) return "C";
            if (avg >= 61) return "D";
            if (avg >= 51) return "E";
            return "F";
        }

        static bool IsPassed(double avg)
        {
            if (avg >= 51)
                return true;

            return false;
        }

        static bool IsEven(int n)
        {
            if (n % 2 == 0)
                return true;

            return false;
        }

        static bool IsPrime(int n)
        {
            if (n <= 1)
                return false;

            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        static int CountDigits(int n)
        {
            if (n == 0)
                return 1;

            if (n < 0)
                n = -n;

            int count = 0;
            while (n > 0)
            {
                count++;
                n /= 10;
            }

            return count;
        }

        static string ReverseNumber(int n)
        {
            if (n == 0)
                return "0";

            string sign = "";
            if (n < 0)
            {
                sign = "-";
                n = -n;
            }

            string reversed = "";
            while (n > 0)
            {
                int digit = n % 10;
                reversed += digit;
                n /= 10;
            }

            return sign + reversed;
        }
    }
}


