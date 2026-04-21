namespace DelegateDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Delegate Demo: Math Operations ===\n");

            // Two test integers
            int num1 = 15;
            int num2 = 5;

            // STEP 3: Create an instance of the MathOperation delegate and assign it the "Add" method
            DelegateDemo.MathOperation operation = DelegateDemo.Add;
            Console.WriteLine($"Delegate assigned to: Add method");

            // STEP 4: Invoke the delegate with two integers and display the result
            int result = operation(num1, num2);
            Console.WriteLine($"Operation: {num1} + {num2} = {result}\n");

            // STEP 5: Change the delegate assignment to the "Subtract" method and invoke it again
            operation = DelegateDemo.Subtract;
            Console.WriteLine($"Delegate assigned to: Subtract method");
            result = operation(num1, num2);
            Console.WriteLine($"Operation: {num1} - {num2} = {result}\n");

            // Bonus: Also try the Multiply method
            operation = DelegateDemo.Multiply;
            Console.WriteLine($"Delegate assigned to: Multiply method");
            result = operation(num1, num2);
            Console.WriteLine($"Operation: {num1} * {num2} = {result}\n");

            Console.WriteLine("=== Program Complete ===");
        }
    }
}

