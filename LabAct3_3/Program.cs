using System;

class Activity3
{
    static void Main()
    {
        float[] scores = new float[5];

        for (int i = 0; i < scores.Length; i++)
        {
            Console.Write($"Enter percentage score #{i + 1}: ");
            scores[i] = float.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nGrade Results:");

        foreach (float score in scores)
        {
            char grade;

            if (score >= 90)
                grade = 'A';
            else if (score >= 80)
                grade = 'B';
            else if (score >= 70)
                grade = 'C';
            else if (score >= 60)
                grade = 'D';
            else
                grade = 'F';

            Console.Write($"Score: {score} → Grade: {grade} → Feedback: ");

            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent work!");
                    break;
                case 'B':
                    Console.WriteLine("Good job!");
                    break;
                case 'C':
                    Console.WriteLine("Fair performance.");
                    break;
                case 'D':
                    Console.WriteLine("Needs improvement.");
                    break;
                case 'F':
                    Console.WriteLine("Failed. Study harder.");
                    break;
            }
        }
    }
}

