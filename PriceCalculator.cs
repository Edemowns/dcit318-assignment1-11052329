using System;

class TicketPriceCalculator
{
    static void Main()
    {
        bool continueRunning = true;
        
        while (continueRunning)
        {
            Console.WriteLine("Ticket Price Calculator");
            Console.WriteLine("-----------------------");
            
            int age;
            bool isValidInput = false;
            
            do
            {
                Console.Write("Enter your age: ");
                string input = Console.ReadLine();
                
                // Check if input is a valid integer
                if (!int.TryParse(input, out age))
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                    continue;
                }
                
                // Check if age is positive
                if (age < 0)
                {
                    Console.WriteLine("Error: Age cannot be negative. Please try again.");
                    continue;
                }
                
                // Check for reasonable upper limit (optional)
                if (age > 120)
                {
                    Console.WriteLine("Warning: Age seems unusually high. Please verify your input.");
                    // Continue anyway as this might be valid
                }
                
                isValidInput = true;
                
            } while (!isValidInput);
            
            // Calculate ticket price
            int price = (age <= 12 || age >= 65) ? 7 : 10;
            
            Console.WriteLine($"Your ticket price is: GHC{price}");
            
            // Ask if user wants to continue
            Console.Write("\nCalculate another ticket price? (Y/N): ");
            string response = Console.ReadLine().Trim().ToUpper();
            
            if (response != "Y")
            {
                continueRunning = false;
                Console.WriteLine("\nThank you for using the Ticket Price Calculator!");
            }
            else
            {
                Console.Clear(); // Optional: Clears the console for fresh start
            }
        }
    }
}