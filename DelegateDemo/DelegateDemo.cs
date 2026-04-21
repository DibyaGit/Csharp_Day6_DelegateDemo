namespace DelegateDemo
{
    public class DelegateDemo
    {
        // STEP 1: Create a delegate type called "MathOperation"
        // This delegate can point to any method that takes two integers and returns an integer
        public delegate int MathOperation(int a, int b);

        // STEP 2: Implement three methods that match the MathOperation delegate signature

        // Method a: Add - returns the sum of two integers
        public static int Add(int x, int y)
        {
            return x + y;
        }

        // Method b: Subtract - returns the difference of two integers
        public static int Subtract(int x, int y)
        {
            return x - y;
        }

        // Method c: Multiply - returns the product of two integers
        public static int Multiply(int x, int y)
        {
            return x * y;
        }
    }
}
