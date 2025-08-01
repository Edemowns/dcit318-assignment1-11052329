using System;

class GradeCalculator
{
    static void Main()
    {
        bool continueRunning = true;
        
        while (continueRunning)
        {
            Console.WriteLine("Grade Calculator");
            Console.WriteLine("----------------");
            
            int grade;
            bool isValidInput = false;
            
            do
            {
                Console.Write("Enter your numerical grade (0-100): ");
                string input = Console.ReadLine();
                
                // Check if input is a valid integer
                if (!int.TryParse(input, out grade))
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                    continue;
                }
                
                // Check if grade is within valid range
                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Error: Grade must be between 0 and 100. Please try again.");
                    continue;
                }
                
                isValidInput = true;
                
            } while (!isValidInput);
            
            // Determine letter grade
            if (grade >= 90)
            {
                Console.WriteLine("Your letter grade is: A");
            }
            else if (grade >= 80)
            {
                Console.WriteLine("Your letter grade is: B");
            }
            else if (grade >= 70)
            {
                Console.WriteLine("Your letter grade is: C");
            }
            else if (grade >= 60)
            {
                Console.WriteLine("Your letter grade is: D");
            }
            else
            {
                Console.WriteLine("Your letter grade is: F");
            }
            
            // Ask if user wants to continue
            Console.Write("\nWould you like to calculate another grade? (Y/N): ");
            string response = Console.ReadLine().Trim().ToUpper();
            
            if (response != "Y")
            {
                continueRunning = false;
            }
            
            Console.Clear(); // Optional: Clears the console for fresh start
        }
        
        Console.WriteLine("\nThank you for using the Grade Calculator!");
    }
}