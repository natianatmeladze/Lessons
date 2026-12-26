using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Homework_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task1

            //int[] evenNums = [2, 4, 6, 8];
            //int[] oddNums = [1, 3, 5, 7];
            //int[] resultNums = new int[evenNums.Length + oddNums.Length];

            //for(int i=0; i<evenNums.Length; i++)
            //{
            //    resultNums[i]=evenNums[i];
            //}

            //for(int i=0; i<oddNums.Length; i++)
            //{
            //    resultNums[evenNums.Length + i]=oddNums[i];
            //}
            //Console.WriteLine("result numbers array is: ");
            //foreach(int i in resultNums)
            //{
            //    Console.Write(i + " ");
            //}

            #endregion

            #region task2

            //int[] array = [3, -1, 5, -4, 4, -5, 6, -2, 7, 9, -3];
            //Console.WriteLine("targetSum:");

            //if (!int.TryParse(Console.ReadLine(), out int targetSum))
            //{
            //    Console.WriteLine("Invalid number!");
            //    return;
            //}

            //int count = 0;
            //for (int i = 0; i < array.Length; i++)
            //{
            //    for (int j = i + 1; j < array.Length; j++)
            //    {
            //        if (array[i] + array[j] == targetSum)
            //        {
            //            count++;
            //        }
            //    }
            //}

            //int[,] resultArray = new int[count, 2];
            //int index = 0;

            //for (int i = 0; i < array.Length; i++)
            //{
            //    for (int j = i + 1; j < array.Length; j++)
            //    {
            //        if (array[i] + array[j] == targetSum)
            //        {
            //            resultArray[index, 0] = array[i];
            //            resultArray[index, 1] = array[j];
            //            index++;
            //        }
            //    }
            //}

            //for (int i = 0; i < count; i++)
            //{
            //    Console.WriteLine($"[{resultArray[i, 0]}, {resultArray[i, 1]}]");
            //}

            #endregion
        }
    }
}
