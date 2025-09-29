using System; // Provides access to Console class
using System.Collections.Generic; // Provides access to List<T> class

class Program
{
    static void Main()
    {
        // ------------------------------
        // 1. One-dimensional string array
        // ------------------------------
        string[] stringArray = { "Apple", "Banana", "Cherry", "Date" }; // Create string array

        Console.WriteLine("String Array: ");
        for (int i = 0; i < stringArray.Length; i++) // Display all items with their index
        {
            Console.WriteLine($"{i}: {stringArray[i]}"); // Print index and value
        }

        Console.Write("Select an index of the string array: "); // Ask user for index
        int stringIndex = int.Parse(Console.ReadLine()); // Read input and convert to integer

        // Check if index is valid
        if (stringIndex >= 0 && stringIndex < stringArray.Length)
        {
            Console.WriteLine($"You selected: {stringArray[stringIndex]}"); // Display the string
        }
        else
        {
            Console.WriteLine("Invalid index!"); // Message if index doesn't exist
        }

        // ------------------------------
        // 2. One-dimensional integer array
        // ------------------------------
        int[] intArray = { 10, 20, 30, 40, 50 }; // Create integer array

        Console.WriteLine("\nInteger Array: ");
        for (int i = 0; i < intArray.Length; i++) // Display all items with their index
        {
            Console.WriteLine($"{i}: {intArray[i]}"); // Print index and value
        }

        Console.Write("Select an index of the integer array: "); // Ask user for index
        int intIndex = int.Parse(Console.ReadLine()); // Read input and convert to integer

        // Check if index is valid
        if (intIndex >= 0 && intIndex < intArray.Length)
        {
            Console.WriteLine($"You selected: {intArray[intIndex]}"); // Display the integer
        }
        else
        {
            Console.WriteLine("Invalid index!"); // Message if index doesn't exist
        }

        // ------------------------------
        // 3. List of strings
        // ------------------------------
        List<string> stringList = new List<string> { "Red", "Green", "Blue", "Yellow" }; // Create list of strings

        Console.WriteLine("\nString List: ");
        for (int i = 0; i < stringList.Count; i++) // Display all items with their index
        {
            Console.WriteLine($"{i}: {stringList[i]}"); // Print index and value
        }

        Console.Write("Select an index of the list: "); // Ask user for index
        int listIndex = int.Parse(Console.ReadLine()); // Read input and convert to integer

        // Check if index is valid
        if (listIndex >= 0 && listIndex < stringList.Count)
        {
            Console.WriteLine($"You selected: {stringList[listIndex]}"); // Display the item
        }
        else
        {
            Console.WriteLine("Invalid index!"); // Message if index doesn't exist
        }

        Console.WriteLine("\nPress any key to exit..."); // Message before closing
        Console.ReadKey(); // Pause the console so user can see results
    }
}
