using mini_Student_Grade_Manager.Enums;

namespace mini_Student_Grade_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] studentsGrades = new int[5];

            ReadGrades(ref studentsGrades);
            Console.WriteLine("\n\n--- Report ---");
            for (int i = 0; i < studentsGrades.Length; i++)
                Console.WriteLine($"Student {i + 1}: {studentsGrades[i]} -> Grade: {GetGrade(studentsGrades[i])}");

            GetMinMax(studentsGrades, out int min, out int max);
            Console.WriteLine($"Average: {CalculateAverage(studentsGrades)}");
            Console.WriteLine($"Highest Score: {max}");
        }
        static void ReadGrades(ref int[] studentsGrades)
        {
            for (int i = 0; i < studentsGrades.Length; i++)
            {
                Console.Write($"Enter Score for student {i + 1}: ");

                while (!int.TryParse(Console.ReadLine(), out studentsGrades[i]) && studentsGrades[i] >= 0)
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer grade >= 0: ");
                    Console.Write($"Enter Score for student {i + 1}: ");

                }
                if (studentsGrades[i] < 0)
                {
                    Console.WriteLine("Grade cannot be negative. Please enter a valid integer grade >= 0: ");
                    i--;
                }

            }
        }
        static Grade GetGrade(int grade)
        {
            return grade switch
            {
                >= 90 => Grade.A,
                >= 80 => Grade.B,
                >= 70 => Grade.C,
                >= 60 => Grade.D,
                _ => Grade.F
            };
        }
        static double CalculateAverage(int[] studentsGrades)
        {
            int sum = 0;
            foreach (int grade in studentsGrades)
                sum += grade;
            return (double)sum / studentsGrades.Length;
        }

        static void GetMinMax(int[] gradees, out int min, out int max)
        {
            min = gradees[0];
            max = gradees[0];

            foreach (int grade in gradees)
            {
                if (grade < min)
                    min = grade;
                else if (grade > max)
                    max = grade;
            }
        }
    }
}
