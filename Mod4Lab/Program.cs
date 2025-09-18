using System;

namespace Mod4Lab
{
    class Program
    {
        // Main Method
        static void Main(string[] args)
        {
            // Output introduction
            Console.WriteLine("🦁 Welcome to Como Park Zoo! 🐘");
            Console.WriteLine("================================");

            // First, let's see a simple array example
            Console.WriteLine("Here are some animals we already have:");
            // Create animals array
            string[] animals = { "Sea Lion", "Giraffe", "Lemur", "Polar Bear" };

            // Output the animals in the array
            for (int i = 0; i < animals.Length; i++)
            {
                Console.WriteLine($"- {animals[i]}");
            }

            Console.WriteLine("\nNow let's add your animals to the Como Zoo!\n");
            // Use a while loop to get valid input
            Console.Write("How many animals do you want to add? ");
            int numAnimals;
            while (!int.TryParse(Console.ReadLine(), out numAnimals) || numAnimals <= 0)
            {
                Console.Write("Please enter a number greater than 0: ");
            }

            // Create an array to store animal names
            string[] NewAnimals = new string[numAnimals];

            // Use a for loop to collect animal names
            for (int i = 0; i < numAnimals; i++)
            {
                Console.Write($"Enter animal #{i + 1}: ");
                NewAnimals[i] = Console.ReadLine();
            }

            // Display all new animals using another for loop
            Console.WriteLine("\nYour new Como Zoo animals:");
            Console.WriteLine("-----------------");
            for (int i = 0; i < NewAnimals.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {NewAnimals[i]}");
            }

            Console.WriteLine($"\nYou added {NewAnimals.Length} animals in to Como zoo!");
            

        }
    }
}