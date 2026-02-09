namespace Session_5
{
    internal class Program
    {
        #region P1 Q1
        enum DaysOfWeek
        {
            Saturday = 1,
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
        }
        #endregion

        static void Main(string[] args)
        {
            #region P1 Q1
            //bool isParsed = false;
            //int dayNumber;

            //do
            //{
            //    Console.WriteLine("Enter day number (1-7): ");
            //    isParsed = int.TryParse(Console.ReadLine(), out dayNumber);
            //}
            //while (!isParsed || !Enum.IsDefined(typeof(DayOfWeek), dayNumber));

            //DayOfWeek selectedDay;

            //switch (dayNumber)
            //{
            //    case 1:
            //        selectedDay = DayOfWeek.Saturday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's the weekend");
            //        break;
            //    case 2:
            //        selectedDay = DayOfWeek.Sunday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's a work day");
            //        break;
            //    case 3:
            //        selectedDay = DayOfWeek.Monday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's a work day");
            //        break;
            //    case 4:
            //        selectedDay = DayOfWeek.Tuesday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's a work day");
            //        break;
            //    case 5:
            //        selectedDay = DayOfWeek.Wednesday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's a work day");
            //        break;
            //    case 6:
            //        selectedDay = DayOfWeek.Thursday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's a work day");
            //        break;
            //    case 7:
            //        selectedDay = DayOfWeek.Friday;
            //        Console.WriteLine($"Day: {selectedDay}\nit's the weekend");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid input. Please enter a number between 1 and 7.");
            //        break;

            //}

            #endregion

            #region P2 Q1
            //Console.Write("Enter Array Size: ");
            //bool isParsed = int.TryParse(Console.ReadLine(), out int arraySize);
            //while (!isParsed || arraySize <= 0)
            //{
            //    Console.WriteLine("Invalid input. Please enter a positive integer for the array size.");
            //    isParsed = int.TryParse(Console.ReadLine(), out arraySize);
            //}
            //int[] numbers = new int[arraySize];
            //for (int i = 0; i < arraySize; i++)
            //{
            //    isParsed = false;
            //    while (!isParsed)
            //    {
            //        Console.Write($"Enter element #{i} in the array as int: ");
            //        isParsed = int.TryParse(Console.ReadLine(), out numbers[i]);
            //    }
            //}

            ////Calculate the Sum
            //int sum = 0;
            //double average = 0;
            //int max = numbers[0];
            //int min = numbers[0];
            //int[] revercedArray = new int[arraySize];
            //for (int i = 0, j = arraySize - 1; i < arraySize; i++)
            //{
            //    //calculate sum
            //    sum += numbers[i];

            //    //calculate max
            //    if (numbers[i] > max)
            //    {
            //        max = numbers[i];
            //    }
            //    //calculate min
            //    else if (numbers[i] < min)
            //    {
            //        min = numbers[i];
            //    }
            //    revercedArray[j] = numbers[i];
            //    j--;
            //}
            ////calculate average
            //average = (double)sum / arraySize;

            //Console.Write($"Sum = {sum}\nAverage = {average}\nMax = {max}\nMin = {min}\nReverse = {String.Join(' ', revercedArray)}");
            #endregion

            #region P2 Q2
            //int[,] studentsGrades = new int[3, 4];
            //for (int i = 0; i < studentsGrades.GetLength(0); i++)
            //{
            //    for (int j = 0; j < studentsGrades.GetLength(1); j++)
            //    {
            //        bool isParsed = false;
            //        while (!isParsed)
            //        {
            //            Console.Write($"Enter grade #{j} for student #{i}: ");
            //            isParsed = int.TryParse(Console.ReadLine(), out studentsGrades[i, j]);
            //        }
            //    }
            //    Console.WriteLine("\n-------------------------------------------\n");
            //}

            //double[] studentAverage = new double[studentsGrades.GetLength(0)];
            //for (int i = 0; i < studentsGrades.GetLength(0); i++)
            //{
            //    int sum = 0;
            //    for (int j = 0; j < studentsGrades.GetLength(1); j++)
            //    {
            //        sum += studentsGrades[i, j];
            //    }
            //    studentAverage[i] = (double)sum / studentsGrades.GetLength(1);
            //}

            //double[] classAverage = new double[studentsGrades.GetLength(1)];
            //for (int j = 0; j < studentsGrades.GetLength(1); j++)
            //{
            //    int sum = 0;
            //    for (int i = 0; i < studentsGrades.GetLength(0); i++)
            //    {
            //        sum += studentsGrades[i, j];
            //    }
            //    classAverage[j] = (double)sum / studentsGrades.GetLength(0);
            //}
            #endregion

            #region P3 Q1
            //double num1, num2, result;
            //char op = 'e';

            //Console.Write("Enter first number: ");
            //while (!double.TryParse(Console.ReadLine(), out num1))
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("Invalid input. Please enter a valid number: ");
            //    Console.ResetColor();
            //    Console.WriteLine("Enter first number: ");

            //}

            //Console.Write("Enter operation (+,-,*,/): ");
            //char.TryParse(Console.ReadLine(), out op);

            //while (!Array.AsReadOnly<char>(['+', '-', '*', '/']).Contains(op))
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("Invalid input. Please enter a valid operation (+,-,*,/): ");
            //    Console.ResetColor();
            //    Console.Write("Enter operation (+,-,*,/): ");
            //    char.TryParse(Console.ReadLine(), out op);
            //}

            //Console.Write("Enter second number: ");
            //while (!double.TryParse(Console.ReadLine(), out num2))
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("Invalid input. Please enter a valid number: ");
            //    Console.ResetColor();
            //    Console.WriteLine("Enter second number: ");

            //}
            //result = op switch
            //{
            //    '+' => Add(num1, num2),
            //    '-' => Subtract(num1, num2),
            //    '*' => Multiply(num1, num2),
            //    '/' => Divide(num1, num2),
            //    _ => double.NaN
            //};
            //if (double.IsNaN(result))
            //    Console.WriteLine("An Error Ocuared please enter valid operation");
            //else
            //    Console.WriteLine($"{num1} {op} {num2} = {result}");

            #endregion

            #region P3 Q2
            //double radius, area, circumference;
            //Console.Write("Enter the radius of the circle: ");

            //while (!double.TryParse(Console.ReadLine(), out radius) || radius < 0)
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("Invalid input. Please enter a valid non-negative number for the radius: ");
            //    Console.ResetColor();
            //    Console.Write("Enter the radius of the circle: ");
            //}
            //CalculateCircle(radius, out area, out circumference);
            //Console.WriteLine($"For a circle with radius {radius}:\nArea = {area}\nCircumference = {circumference}");
            #endregion
        }

        #region P3 Q1
        static double Add(double num1, double num2)
        {
            return num1 + num2;
        }
        static double Subtract(double num1, double num2)
        {
            return num1 - num2;
        }
        static double Multiply(double num1, double num2)
        {
            return num1 * num2;
        }
        static double Divide(double num1, double num2)
        {
            try
            {
                return num1 / num2;
            }
            catch (DivideByZeroException ex)
            {
                //Console.WriteLine("Error: Division by zero is not allowed.");
                Console.WriteLine(ex.Message);
                return double.NaN;
            }
        }
        #endregion

        #region P3 Q2
        static void CalculateCircle(double radius, out double area, out double circircumference)
        {
            area = Math.PI * Math.Pow(radius, 2);
            circircumference = 2 * Math.PI * radius;
        }
        #endregion
    }
}
