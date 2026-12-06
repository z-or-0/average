using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Class Average Program By Prasanna Sharma");
        int gradecounter = 1;
        int total = 0;
        while (gradecounter <= 5)
        {
            Console.Write("Enter the student grades: ");
            int grade = Convert.ToInt32(Console.ReadLine());
            total = total + grade;
            gradecounter = gradecounter + 1;
        }
        Console.WriteLine("The class average is: " + total / 5.0);
    }
}