using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        bool continueRunning = true;
        
        while (continueRunning)
        {
            Console.WriteLine("Triangle Type Identifier");
            Console.WriteLine("------------------------");
            
            // Initialize variables with default values
            double side1 = 0, side2 = 0, side3 = 0;
            bool isValidInput = false;
            
            do
            {
                Console.Write("Enter length of side 1: ");
                string input1 = Console.ReadLine();
                
                Console.Write("Enter length of side 2: ");
                string input2 = Console.ReadLine();
                
                Console.Write("Enter length of side 3: ");
                string input3 = Console.ReadLine();
                
                // Check if all inputs are valid numbers
                bool isInput1Valid = double.TryParse(input1, out side1);
                bool isInput2Valid = double.TryParse(input2, out side2);
                bool isInput3Valid = double.TryParse(input3, out side3);
                
                if (!isInput1Valid || !isInput2Valid || !isInput3Valid)
                {
                    Console.WriteLine("Error: All sides must be valid numbers. Please try again.");
                    continue;
                }
                
                // Check if all sides are positive
                if (side1 <= 0 || side2 <= 0 || side3 <= 0)
                {
                    Console.WriteLine("Error: All sides must be positive numbers. Please try again.");
                    continue;
                }
                
                // Check triangle inequality theorem
                if (side1 + side2 <= side3 || 
                    side1 + side3 <= side2 || 
                    side2 + side3 <= side1)
                {
                    Console.WriteLine("Error: These sides do not form a valid triangle. The sum of any two sides must be greater than the third.");
                    continue;
                }
                
                isValidInput = true;
                
            } while (!isValidInput);
            
            // Determine triangle type
            if (side1 == side2 && side2 == side3)
            {
                Console.WriteLine("This is an Equilateral triangle");
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                Console.WriteLine("This is an Isosceles triangle");
            }
            else
            {
                Console.WriteLine("This is a Scalene triangle");
            }
            
            // Ask if user wants to continue
            Console.Write("\nIdentify another triangle? (Y/N): ");
            string response = Console.ReadLine()?.Trim().ToUpper();
            
            if (response != "Y")
            {
                continueRunning = false;
                Console.WriteLine("\nThank you for using the Triangle Type Identifier!");
            }
            else
            {
                Console.Clear();
            }
        }
    }
}